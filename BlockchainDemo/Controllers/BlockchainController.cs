using Microsoft.AspNetCore.Mvc;
using BlockchainDemo.Services;

namespace BlockchainDemo.Controllers
{
	public class BlockchainController : Controller
	{
		private readonly IBlockchainService _blockchainService;

		public BlockchainController(IBlockchainService blockchainService)
		{
			_blockchainService = blockchainService;
		}

		public IActionResult Index()
		{
			_blockchainService.CreateTransaction("Hassan", "Mohammed", 20);
			_blockchainService.CreateTransaction("Mohammed", "Khalid", 6);
			_blockchainService.MinePendingTransactions("Miner1");

			ViewBag.IsValid = _blockchainService.IsChainValid();
			ViewBag.Blockchain = _blockchainService.Chain;

			return View();
		}
	}
}
