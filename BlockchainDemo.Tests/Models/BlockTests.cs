using BlockchainDemo.Models;

namespace BlockchainDemo.Tests.Models
{
	public class BlockTests
	{
		private static IList<Transaction> SampleTransactions() =>
			new List<Transaction>
			{
				new Transaction("Alice", "Bob", 10m),
				new Transaction("Bob", "Charlie", 5m)
			};

		[Fact]
		public void Constructor_SetsProperties()
		{
			var ts = new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc);
			var txs = SampleTransactions();

			var block = new Block(1, ts, txs, "prev_hash");

			Assert.Equal(1, block.Index);
			Assert.Equal(ts, block.TimeStamp);
			Assert.Same(txs, block.Transactions);
			Assert.Equal("prev_hash", block.PreviousHash);
			Assert.Equal(0, block.Nonce);
		}

		[Fact]
		public void Constructor_CalculatesHashAutomatically()
		{
			var block = new Block(0, DateTime.UtcNow, new List<Transaction>(), "0");

			Assert.NotNull(block.Hash);
			Assert.NotEmpty(block.Hash);
		}

		[Fact]
		public void CalculateHash_ReturnsSameValueForSameState()
		{
			var ts = new DateTime(2025, 6, 15, 12, 0, 0, DateTimeKind.Utc);
			var txs = new List<Transaction> { new Transaction("A", "B", 1m) };
			var block = new Block(0, ts, txs, "0");

			var hash1 = block.CalculateHash();
			var hash2 = block.CalculateHash();

			Assert.Equal(hash1, hash2);
		}

		[Fact]
		public void CalculateHash_ReturnsHexString()
		{
			var block = new Block(0, DateTime.UtcNow, new List<Transaction>(), "0");

			Assert.Matches("^[0-9A-F]{64}$", block.Hash);
		}

		[Fact]
		public void CalculateHash_DiffersForDifferentIndex()
		{
			var ts = new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc);
			var txs = new List<Transaction>();

			var block1 = new Block(0, ts, txs, "0");
			var block2 = new Block(1, ts, txs, "0");

			Assert.NotEqual(block1.Hash, block2.Hash);
		}

		[Fact]
		public void CalculateHash_DiffersForDifferentPreviousHash()
		{
			var ts = new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc);
			var txs = new List<Transaction>();

			var block1 = new Block(0, ts, txs, "aaa");
			var block2 = new Block(0, ts, txs, "bbb");

			Assert.NotEqual(block1.Hash, block2.Hash);
		}

		[Fact]
		public void CalculateHash_DiffersForDifferentTransactions()
		{
			var ts = new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc);
			var txs1 = new List<Transaction> { new Transaction("A", "B", 1m) };
			var txs2 = new List<Transaction> { new Transaction("A", "B", 2m) };

			var block1 = new Block(0, ts, txs1, "0");
			var block2 = new Block(0, ts, txs2, "0");

			Assert.NotEqual(block1.Hash, block2.Hash);
		}

		[Fact]
		public void CalculateHash_ChangesWhenNonceChanges()
		{
			var ts = new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc);
			var block = new Block(0, ts, new List<Transaction>(), "0");

			var hashBefore = block.CalculateHash();
			block.Nonce = 999;
			var hashAfter = block.CalculateHash();

			Assert.NotEqual(hashBefore, hashAfter);
		}

		[Fact]
		public void CalculateHash_MatchesConstructorHash()
		{
			var block = new Block(0, DateTime.UtcNow, new List<Transaction>(), "0");

			Assert.Equal(block.CalculateHash(), block.Hash);
		}

		[Fact]
		public void MineBlock_ProducesHashWithLeadingZeros()
		{
			var block = new Block(0, DateTime.UtcNow, new List<Transaction>(), "0");

			block.MineBlock(2);

			Assert.StartsWith("00", block.Hash);
		}

		[Fact]
		public void MineBlock_HashMatchesCalculation()
		{
			var block = new Block(0, DateTime.UtcNow, new List<Transaction>(), "0");

			block.MineBlock(2);

			Assert.Equal(block.CalculateHash(), block.Hash);
		}

		[Fact]
		public void MineBlock_IncrementsNonce()
		{
			var block = new Block(0, DateTime.UtcNow, new List<Transaction>(), "0");
			var initialNonce = block.Nonce;

			block.MineBlock(1);

			Assert.True(block.Nonce >= initialNonce);
		}

		[Fact]
		public void MineBlock_DifficultyZero_AcceptsAnyHash()
		{
			var block = new Block(0, DateTime.UtcNow, new List<Transaction>(), "0");

			block.MineBlock(0);

			Assert.NotNull(block.Hash);
			Assert.Equal(block.CalculateHash(), block.Hash);
		}

		[Fact]
		public void Constructor_WithEmptyTransactions()
		{
			var block = new Block(0, DateTime.UtcNow, new List<Transaction>(), "0");

			Assert.Empty(block.Transactions);
			Assert.NotNull(block.Hash);
		}
	}
}
