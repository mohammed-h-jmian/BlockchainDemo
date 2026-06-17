using BlockchainDemo.Models;

namespace BlockchainDemo.Tests.Models
{
	public class BlockchainTests
	{
		[Fact]
		public void Constructor_InitializesChainWithGenesisBlock()
		{
			var bc = new Blockchain();

			Assert.Single(bc.Chain);
			Assert.Equal(0, bc.Chain[0].Index);
			Assert.Equal("0", bc.Chain[0].PreviousHash);
			Assert.Empty(bc.Chain[0].Transactions);
		}

		[Fact]
		public void Constructor_InitializesEmptyPendingTransactions()
		{
			var bc = new Blockchain();

			Assert.Empty(bc.PendingTransactions);
		}

		[Fact]
		public void Constructor_SetsDefaultDifficulty()
		{
			var bc = new Blockchain();

			Assert.Equal(3, bc.Difficulty);
		}

		[Fact]
		public void Constructor_SetsDefaultMiningReward()
		{
			var bc = new Blockchain();

			Assert.Equal(50m, bc.MiningReward);
		}

		[Fact]
		public void GetLatestBlock_ReturnsGenesisBlockInitially()
		{
			var bc = new Blockchain();

			var latest = bc.GetLatestBlock();

			Assert.Same(bc.Chain[0], latest);
		}

		[Fact]
		public void CreateTransaction_AddsToPendingTransactions()
		{
			var bc = new Blockchain();
			var tx = new Transaction("Alice", "Bob", 10m);

			bc.CreateTransaction(tx);

			Assert.Single(bc.PendingTransactions);
			Assert.Same(tx, bc.PendingTransactions[0]);
		}

		[Fact]
		public void CreateTransaction_MultipleTransactions()
		{
			var bc = new Blockchain();

			bc.CreateTransaction(new Transaction("A", "B", 1m));
			bc.CreateTransaction(new Transaction("C", "D", 2m));
			bc.CreateTransaction(new Transaction("E", "F", 3m));

			Assert.Equal(3, bc.PendingTransactions.Count);
		}

		[Fact]
		public void MinePendingTransactions_AddsBlockToChain()
		{
			var bc = new Blockchain { Difficulty = 1 };
			bc.CreateTransaction(new Transaction("Alice", "Bob", 10m));

			bc.MinePendingTransactions("Miner1");

			Assert.Equal(2, bc.Chain.Count);
		}

		[Fact]
		public void MinePendingTransactions_NewBlockContainsPendingTransactions()
		{
			var bc = new Blockchain { Difficulty = 1 };
			bc.CreateTransaction(new Transaction("Alice", "Bob", 10m));
			bc.CreateTransaction(new Transaction("Bob", "Charlie", 5m));

			bc.MinePendingTransactions("Miner1");

			var minedBlock = bc.Chain[1];
			Assert.Equal(2, minedBlock.Transactions.Count);
		}

		[Fact]
		public void MinePendingTransactions_ClearsPendingAndAddsReward()
		{
			var bc = new Blockchain { Difficulty = 1 };
			bc.CreateTransaction(new Transaction("Alice", "Bob", 10m));

			bc.MinePendingTransactions("Miner1");

			Assert.Single(bc.PendingTransactions);
			var reward = bc.PendingTransactions[0];
			Assert.Null(reward.FromAddress);
			Assert.Equal("Miner1", reward.ToAddress);
			Assert.Equal(50m, reward.Amount);
		}

		[Fact]
		public void MinePendingTransactions_LinksBlockPreviousHash()
		{
			var bc = new Blockchain { Difficulty = 1 };
			bc.CreateTransaction(new Transaction("Alice", "Bob", 10m));

			bc.MinePendingTransactions("Miner1");

			var genesisHash = bc.Chain[0].Hash;
			Assert.Equal(genesisHash, bc.Chain[1].PreviousHash);
		}

		[Fact]
		public void MinePendingTransactions_NewBlockIndexIncremented()
		{
			var bc = new Blockchain { Difficulty = 1 };
			bc.CreateTransaction(new Transaction("A", "B", 1m));

			bc.MinePendingTransactions("Miner");

			Assert.Equal(1, bc.Chain[1].Index);
		}

		[Fact]
		public void MinePendingTransactions_MultipleMiningRounds()
		{
			var bc = new Blockchain { Difficulty = 1 };

			bc.CreateTransaction(new Transaction("A", "B", 10m));
			bc.MinePendingTransactions("Miner1");

			bc.CreateTransaction(new Transaction("C", "D", 20m));
			bc.MinePendingTransactions("Miner2");

			Assert.Equal(3, bc.Chain.Count);
			Assert.Equal(bc.Chain[1].Hash, bc.Chain[2].PreviousHash);
		}

		[Fact]
		public void MinePendingTransactions_RewardIsFromCustomMiningReward()
		{
			var bc = new Blockchain { Difficulty = 1, MiningReward = 100m };
			bc.CreateTransaction(new Transaction("A", "B", 5m));

			bc.MinePendingTransactions("Miner");

			Assert.Equal(100m, bc.PendingTransactions[0].Amount);
		}

		[Fact]
		public void GetLatestBlock_ReturnsLastMinedBlock()
		{
			var bc = new Blockchain { Difficulty = 1 };
			bc.CreateTransaction(new Transaction("A", "B", 1m));
			bc.MinePendingTransactions("Miner");

			var latest = bc.GetLatestBlock();

			Assert.Same(bc.Chain[^1], latest);
			Assert.Equal(1, latest.Index);
		}

		[Fact]
		public void IsChainValid_ReturnsTrueForNewChain()
		{
			var bc = new Blockchain();

			Assert.True(bc.IsChainValid());
		}

		[Fact]
		public void IsChainValid_ReturnsTrueAfterMining()
		{
			var bc = new Blockchain { Difficulty = 1 };
			bc.CreateTransaction(new Transaction("Alice", "Bob", 10m));
			bc.MinePendingTransactions("Miner1");

			Assert.True(bc.IsChainValid());
		}

		[Fact]
		public void IsChainValid_ReturnsFalseWhenTransactionTampered()
		{
			var bc = new Blockchain { Difficulty = 1 };
			bc.CreateTransaction(new Transaction("Alice", "Bob", 10m));
			bc.MinePendingTransactions("Miner1");

			bc.Chain[1].Transactions[0].Amount = 1000m;

			Assert.False(bc.IsChainValid());
		}

		[Fact]
		public void IsChainValid_ReturnsFalseWhenHashTamperedButNotRecalculated()
		{
			var bc = new Blockchain { Difficulty = 1 };
			bc.CreateTransaction(new Transaction("Alice", "Bob", 10m));
			bc.MinePendingTransactions("Miner1");

			bc.Chain[1].Hash = "TAMPERED";

			Assert.False(bc.IsChainValid());
		}

		[Fact]
		public void IsChainValid_ReturnsFalseWhenPreviousHashTampered()
		{
			var bc = new Blockchain { Difficulty = 1 };
			bc.CreateTransaction(new Transaction("A", "B", 1m));
			bc.MinePendingTransactions("Miner");

			bc.Chain[1].PreviousHash = "TAMPERED";
			bc.Chain[1].Hash = bc.Chain[1].CalculateHash();

			Assert.False(bc.IsChainValid());
		}

		[Fact]
		public void IsChainValid_DetectsTamperingEvenWithRecalculatedHash()
		{
			var bc = new Blockchain { Difficulty = 1 };
			bc.CreateTransaction(new Transaction("A", "B", 10m));
			bc.MinePendingTransactions("Miner");

			bc.CreateTransaction(new Transaction("C", "D", 20m));
			bc.MinePendingTransactions("Miner");

			// Tamper with block 1 and recalculate its hash
			bc.Chain[1].Transactions[0].Amount = 999m;
			bc.Chain[1].Hash = bc.Chain[1].CalculateHash();

			// Block 2's PreviousHash no longer matches block 1's new hash
			Assert.False(bc.IsChainValid());
		}

		[Fact]
		public void MinePendingTransactions_MinedBlockHashStartsWithDifficultyZeros()
		{
			var bc = new Blockchain { Difficulty = 2 };
			bc.CreateTransaction(new Transaction("A", "B", 1m));

			bc.MinePendingTransactions("Miner");

			Assert.StartsWith("00", bc.Chain[1].Hash);
		}

		[Fact]
		public void MinePendingTransactions_WithNoTransactions_StillMinesBlock()
		{
			var bc = new Blockchain { Difficulty = 1 };

			bc.MinePendingTransactions("Miner");

			Assert.Equal(2, bc.Chain.Count);
			Assert.Empty(bc.Chain[1].Transactions);
		}
	}
}
