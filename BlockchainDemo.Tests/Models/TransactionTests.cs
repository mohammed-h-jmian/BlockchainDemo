using BlockchainDemo.Models;

namespace BlockchainDemo.Tests.Models
{
	public class TransactionTests
	{
		[Fact]
		public void Constructor_SetsProperties()
		{
			var tx = new Transaction("Alice", "Bob", 100m);

			Assert.Equal("Alice", tx.FromAddress);
			Assert.Equal("Bob", tx.ToAddress);
			Assert.Equal(100m, tx.Amount);
		}

		[Fact]
		public void Constructor_AllowsNullFromAddress()
		{
			var tx = new Transaction(null, "Miner", 50m);

			Assert.Null(tx.FromAddress);
			Assert.Equal("Miner", tx.ToAddress);
			Assert.Equal(50m, tx.Amount);
		}

		[Fact]
		public void Constructor_ZeroAmount()
		{
			var tx = new Transaction("A", "B", 0m);

			Assert.Equal(0m, tx.Amount);
		}

		[Fact]
		public void Constructor_NegativeAmount()
		{
			var tx = new Transaction("A", "B", -5m);

			Assert.Equal(-5m, tx.Amount);
		}

		[Fact]
		public void ToString_ReturnsExpectedFormat()
		{
			var tx = new Transaction("Alice", "Bob", 42.5m);

			Assert.Equal("Alice->Bob:42.5", tx.ToString());
		}

		[Fact]
		public void ToString_WithNullFromAddress()
		{
			var tx = new Transaction(null, "Miner", 50m);

			Assert.Equal("->Miner:50", tx.ToString());
		}

		[Theory]
		[InlineData("X", "Y", 1, "X->Y:1")]
		[InlineData("Sender", "Receiver", 999.99, "Sender->Receiver:999.99")]
		[InlineData("", "B", 0, "->B:0")]
		public void ToString_VariousInputs(string from, string to, decimal amount, string expected)
		{
			var tx = new Transaction(from, to, amount);

			Assert.Equal(expected, tx.ToString());
		}

		[Fact]
		public void Properties_AreSettable()
		{
			var tx = new Transaction("A", "B", 10m);

			tx.FromAddress = "C";
			tx.ToAddress = "D";
			tx.Amount = 20m;

			Assert.Equal("C", tx.FromAddress);
			Assert.Equal("D", tx.ToAddress);
			Assert.Equal(20m, tx.Amount);
		}
	}
}
