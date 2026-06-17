using Microsoft.AspNetCore.Mvc;
using BlockchainDemo.Models;

namespace BlockchainDemo.Controllers
{
	public class BlockchainController : Controller
	{
		private readonly ILogger<BlockchainController> _logger;

		public BlockchainController(ILogger<BlockchainController> logger)
		{
			_logger = logger;
		}

		public IActionResult Index()
		{
			try
			{
				Blockchain coin = new Blockchain();

				coin.CreateTransaction(new Transaction("Hassan", "Mohammed", 20));
				coin.CreateTransaction(new Transaction("Mohammed", "Khalid", 6));
				coin.MinePendingTransactions("Miner1");

				//coin.Chain[1].Transactions[0].Amount = 1000;

				//coin.Chain[1].Hash = coin.Chain[1].CalculateHash();

				try
				{
					ViewBag.IsValid = coin.IsChainValid();
					ViewBag.ValidationError = null;
				}
				catch (InvalidOperationException ex)
				{
					_logger.LogWarning(ex, "Chain validation failed");
					ViewBag.IsValid = false;
					ViewBag.ValidationError = ex.Message;
				}

				ViewBag.Blockchain = coin;

				return View();
			}
			catch (ArgumentException ex)
			{
				_logger.LogError(ex, "Invalid argument during blockchain operation");
				return View("Error", new ErrorViewModel
				{
					RequestId = HttpContext.TraceIdentifier,
					ErrorMessage = ex.Message
				});
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "Unexpected error in Blockchain/Index");
				return View("Error", new ErrorViewModel
				{
					RequestId = HttpContext.TraceIdentifier,
					ErrorMessage = "An unexpected error occurred while building the blockchain."
				});
			}
		}
	}
}
