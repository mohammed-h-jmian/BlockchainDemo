using System.ComponentModel.DataAnnotations;

namespace BlockchainDemo.Models
{
	public class Transaction
	{
		[StringLength(128)]
		public string? FromAddress { get; set; }

		[Required]
		[StringLength(128)]
		public string ToAddress { get; set; }

		[Range(0.0001, (double)decimal.MaxValue)]
		public decimal Amount { get; set; }

		public Transaction(string? from, string to, decimal amount)
		{
			FromAddress = from;
			ToAddress = to;
			Amount = amount;
		}

		public override string ToString()
		{
			return $"{FromAddress}->{ToAddress}:{Amount}";
		}
	}
}
