namespace BlockchainDemo.Models
{
	public class Transaction
	{
		public string? FromAddress { get; set; }
		public string ToAddress { get; set; }
		public decimal Amount { get; set; }

		public Transaction(string? from, string to, decimal amount)
		{
			FromAddress = from;
			ToAddress = to;
			Amount = amount;
		}

		public static Transaction Create(string? from, string to, decimal amount)
		{
			return new Transaction(from, to, amount);
		}

		public static Transaction CreateReward(string minerAddress, decimal reward)
		{
			return new Transaction(null, minerAddress, reward);
		}

		public override string ToString()
		{
			return $"{FromAddress}->{ToAddress}:{Amount}";
		}
	}
}
