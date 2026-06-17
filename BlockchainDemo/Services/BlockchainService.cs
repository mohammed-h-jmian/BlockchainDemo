using BlockchainDemo.Models;

namespace BlockchainDemo.Services
{
	public class BlockchainService : IBlockchainService
	{
		public Blockchain Chain { get; }

		public BlockchainService()
		{
			Chain = new Blockchain();
		}

		public void CreateTransaction(string from, string to, decimal amount)
		{
			Chain.CreateTransaction(Transaction.Create(from, to, amount));
		}

		public void MinePendingTransactions(string minerAddress)
		{
			Chain.MinePendingTransactions(minerAddress);
		}

		public bool IsChainValid()
		{
			return Chain.IsChainValid();
		}
	}
}
