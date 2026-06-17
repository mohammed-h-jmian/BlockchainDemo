using BlockchainDemo.Controllers;
using BlockchainDemo.Models;
using Microsoft.AspNetCore.Mvc;

namespace BlockchainDemo.Tests.Controllers
{
	public class BlockchainControllerTests
	{
		[Fact]
		public void Index_ReturnsViewResult()
		{
			var controller = new BlockchainController();

			var result = controller.Index();

			Assert.IsType<ViewResult>(result);
		}

		[Fact]
		public void Index_SetsIsValidInViewBag()
		{
			var controller = new BlockchainController();

			var result = controller.Index() as ViewResult;

			Assert.NotNull(result);
			Assert.True((bool)result.ViewData["IsValid"]);
		}

		[Fact]
		public void Index_SetsBlockchainInViewBag()
		{
			var controller = new BlockchainController();

			var result = controller.Index() as ViewResult;

			Assert.NotNull(result);
			var blockchain = result.ViewData["Blockchain"] as Blockchain;
			Assert.NotNull(blockchain);
		}

		[Fact]
		public void Index_BlockchainHasMinedBlocks()
		{
			var controller = new BlockchainController();

			var result = controller.Index() as ViewResult;

			var blockchain = result!.ViewData["Blockchain"] as Blockchain;
			Assert.NotNull(blockchain);
			Assert.True(blockchain.Chain.Count >= 2);
		}

		[Fact]
		public void Index_BlockchainIsValid()
		{
			var controller = new BlockchainController();

			var result = controller.Index() as ViewResult;

			var blockchain = result!.ViewData["Blockchain"] as Blockchain;
			Assert.NotNull(blockchain);
			Assert.True(blockchain.IsChainValid());
		}
	}
}
