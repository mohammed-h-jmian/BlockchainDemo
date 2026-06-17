using BlockchainDemo.Models;

namespace BlockchainDemo.Tests.Models
{
	public class ErrorViewModelTests
	{
		[Fact]
		public void ShowRequestId_ReturnsFalseWhenNull()
		{
			var model = new ErrorViewModel { RequestId = null };

			Assert.False(model.ShowRequestId);
		}

		[Fact]
		public void ShowRequestId_ReturnsFalseWhenEmpty()
		{
			var model = new ErrorViewModel { RequestId = "" };

			Assert.False(model.ShowRequestId);
		}

		[Fact]
		public void ShowRequestId_ReturnsTrueWhenSet()
		{
			var model = new ErrorViewModel { RequestId = "abc-123" };

			Assert.True(model.ShowRequestId);
		}

		[Fact]
		public void RequestId_DefaultIsNull()
		{
			var model = new ErrorViewModel();

			Assert.Null(model.RequestId);
			Assert.False(model.ShowRequestId);
		}
	}
}
