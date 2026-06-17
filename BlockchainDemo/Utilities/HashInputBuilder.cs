using System.Text;

namespace BlockchainDemo.Utilities
{
	public class HashInputBuilder
	{
		private readonly StringBuilder _sb = new();

		public HashInputBuilder Append(object? value)
		{
			_sb.Append(value);
			return this;
		}

		public HashInputBuilder AppendItems<T>(IEnumerable<T> items)
		{
			foreach (var item in items)
				_sb.Append(item);
			return this;
		}

		public string Build() => _sb.ToString();
	}
}
