using System.Security.Cryptography;
using System.Text;

namespace BlockchainDemo.Utilities
{
	public static class CryptoHelper
	{
		public static string ComputeSha256Hash(string rawData)
		{
			var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(rawData));
			return Convert.ToHexString(bytes);
		}
	}
}
