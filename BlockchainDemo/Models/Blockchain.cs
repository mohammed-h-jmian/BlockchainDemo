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

		private Block CreateGenesisBlock()
		{
			return new Block(0, DateTime.Now, new List<Transaction>(), "0");
		}

		public Block GetLatestBlock()
		{
			if (Chain == null || Chain.Count == 0)
				throw new InvalidOperationException("Blockchain has no blocks. The chain may not have been initialized properly.");

			return Chain.Last();
		}

		public void MinePendingTransactions(string minerAddress)
		{
			if (string.IsNullOrWhiteSpace(minerAddress))
				throw new ArgumentException("Miner address cannot be null or empty.", nameof(minerAddress));

			var block = new Block(
				Chain.Count,
				DateTime.Now,
				new List<Transaction>(PendingTransactions),
				GetLatestBlock().Hash
			);

			block.MineBlock(Difficulty);
			Chain.Add(block);

			PendingTransactions.Clear();
			PendingTransactions.Add(new Transaction(null, minerAddress, MiningReward));
		}

		public void CreateTransaction(Transaction transaction)
		{
			if (transaction == null)
				throw new ArgumentNullException(nameof(transaction));

			PendingTransactions.Add(transaction);
		}

		public bool IsChainValid()
		{
			if (Chain == null || Chain.Count == 0)
				throw new InvalidOperationException("Blockchain has no blocks. The chain may not have been initialized properly.");

			for (int i = 1; i < Chain.Count; i++)
			{
				var currentBlock = Chain[i];
				var previousBlock = Chain[i - 1];

				if (currentBlock.Hash != currentBlock.CalculateHash())
					throw new InvalidOperationException(
						$"Block #{currentBlock.Index} has been tampered with. " +
						$"Stored hash does not match the computed hash.");

				if (currentBlock.PreviousHash != previousBlock.Hash)
					throw new InvalidOperationException(
						$"Block #{currentBlock.Index} has a broken link. " +
						$"Its PreviousHash does not match the hash of Block #{previousBlock.Index}.");
			}

			return true;
		}
	}
}
