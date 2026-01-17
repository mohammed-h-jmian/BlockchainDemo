using Microsoft.AspNetCore.Mvc;
using BlockchainDemo.Models;

namespace BlockchainDemo.Controllers
{
	public class BlockchainController : Controller
	{
		public IActionResult Index()
		{
			Blockchain coin = new Blockchain();

			coin.CreateTransaction(new Transaction("Hassan", "Mohammed", 20));
			coin.CreateTransaction(new Transaction("Mohammed", "Khalid", 6));
			coin.MinePendingTransactions("Miner1");

			//coin.Chain[1].Transactions[0].Amount = 1000;

			//coin.Chain[1].Hash = coin.Chain[1].CalculateHash();

			ViewBag.IsValid = coin.IsChainValid();
			ViewBag.Blockchain = coin;

			return View();
		}
	}
}
