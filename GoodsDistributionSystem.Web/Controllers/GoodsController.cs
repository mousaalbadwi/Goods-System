using GoodsDistributionSystem.Domain.Entities;
using GoodsDistributionSystem.Persistence.Contexts;
using GoodsDistributionSystem.Web.Models;
using Microsoft.AspNetCore.Mvc;

namespace GoodsDistributionSystem.Web.Controllers
{
    public class GoodsController : Controller
    {
        private readonly AppDbContext _context;

        public GoodsController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult AddImportedGood()
        {
            return View();
        }

        [HttpPost]
        public IActionResult AddImportedGood(ImportedGoodViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var newGood = new ImportedGood
            {
                Name = model.Name,
                Quantity = model.Quantity,
                Cost = model.Cost,
                ArrivalDate = model.ArrivalDate,
                ImportSource = model.ImportSource
            };

            _context.ImportedGoods.Add(newGood);
            _context.SaveChanges();

            TempData["Success"] = "Imported good added successfully!";
            return RedirectToAction("AddImportedGood");
        }
    }
}
