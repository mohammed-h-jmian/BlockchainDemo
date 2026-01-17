using System;
using System.Security.Cryptography;
using System.Text;
using System.Collections.Generic;

namespace BlockchainDemo.Models
{
	public class Block
	{
		public int Index { get; set; }
		public DateTime TimeStamp { get; set; }
		public IList<Transaction> Transactions { get; set; }
		public string PreviousHash { get; set; }
		public string Hash { get; set; }
		public long Nonce { get; set; }

		public Block(int index, DateTime timeStamp, IList<Transaction> transactions, string previousHash)
		{
			Index = index;
			TimeStamp = timeStamp;
			Transactions = transactions;
			PreviousHash = previousHash;
			Hash = CalculateHash();
		}

		public string CalculateHash()
		{
			using (SHA256 sha256 = SHA256.Create())
			{
				var rawData = $"{Index}{TimeStamp}{PreviousHash}{Nonce}{string.Join("", Transactions)}";
				var bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(rawData));
				return Convert.ToHexString(bytes);
			}
		}

		public void MineBlock(int difficulty)
		{
			string target = new string('0', difficulty);

			while (!Hash.StartsWith(target))
			{
				Nonce++;
				Hash = CalculateHash();
			}

			Console.WriteLine($"Block mined: {Hash}");
		}
	}
}
