using BlockchainDemo.Models;

namespace BlockchainDemo.Services
{
	public interface IBlockchainService
	{
		Blockchain Chain { get; }
		void CreateTransaction(string from, string to, decimal amount);
		void MinePendingTransactions(string minerAddress);
		bool IsChainValid();
	}
}
