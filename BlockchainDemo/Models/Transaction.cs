namespace BlockchainDemo.Models
{
	public class Transaction
	{
		public string? FromAddress { get; set; }
		public string ToAddress { get; set; }
		public decimal Amount { get; set; }

		public Transaction(string? from, string to, decimal amount)
		{
			if (string.IsNullOrWhiteSpace(to))
				throw new ArgumentException("Recipient address cannot be null or empty.", nameof(to));

			if (amount <= 0)
				throw new ArgumentOutOfRangeException(nameof(amount), amount, "Transaction amount must be positive.");

			FromAddress = from;
			ToAddress = to;
			Amount = amount;
		}

		public override string ToString()
		{
			return $"{FromAddress ?? "(mining reward)"}->{ToAddress}:{Amount}";
		}
	}
}
