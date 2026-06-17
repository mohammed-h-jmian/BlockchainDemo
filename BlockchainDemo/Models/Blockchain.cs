using System;
using System.Collections.Generic;
using System.Linq;

namespace BlockchainDemo.Models
{
	public class Blockchain
	{
		public IList<Block> Chain { get; set; }
		public int Difficulty { get; set; } = 3;
		public IList<Transaction> PendingTransactions { get; set; }
		public decimal MiningReward { get; set; } = 50;

		public Blockchain()
		{
			Chain = new List<Block> { CreateGenesisBlock() };
			PendingTransactions = new List<Transaction>();
		}

		private static Block CreateGenesisBlock()
		{
			return new Block(0, DateTime.Now, new List<Transaction>(), "0");
		}

		public Block GetLatestBlock()
		{
			return Chain.Last();
		}

		public void MinePendingTransactions(string minerAddress)
		{
			var block = new Block(
				Chain.Count,
				DateTime.Now,
				new List<Transaction>(PendingTransactions),
				GetLatestBlock().Hash
			);

			block.MineBlock(Difficulty);
			Chain.Add(block);

			PendingTransactions.Clear();
			PendingTransactions.Add(Transaction.CreateReward(minerAddress, MiningReward));
		}

		public void CreateTransaction(Transaction transaction)
		{
			PendingTransactions.Add(transaction);
		}

		public bool IsChainValid()
		{
			for (int i = 1; i < Chain.Count; i++)
			{
				var currentBlock = Chain[i];
				var previousBlock = Chain[i - 1];

				if (currentBlock.Hash != currentBlock.CalculateHash())
					return false;

				if (currentBlock.PreviousHash != previousBlock.Hash)
					return false;
			}

			return true;
		}
	}
}
