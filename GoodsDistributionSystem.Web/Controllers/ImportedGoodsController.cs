using GoodsDistributionSystem.Domain.Entities;
using GoodsDistributionSystem.Persistence.Contexts;
using GoodsDistributionSystem.Web.Models;
using Microsoft.AspNetCore.Mvc;

namespace GoodsDistributionSystem.Web.Controllers
{
    public class ImportedGoodsController : Controller
    {
        private readonly AppDbContext _context;

        public ImportedGoodsController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var goods = _context.ImportedGoods
                .Select(g => new ImportedGoodViewModel
                {
                    Name = g.Name,
                    Quantity = g.Quantity,
                    Cost = g.Cost,
                    ArrivalDate = g.ArrivalDate,
                    ImportSource = g.ImportSource
                }).ToList();

            return View("ImportedGoodsList", goods);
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

            var good = new ImportedGood
            {
                Name = model.Name,
                Quantity = model.Quantity,
                Cost = model.Cost,
                ArrivalDate = model.ArrivalDate,
                ImportSource = model.ImportSource
            };

            _context.ImportedGoods.Add(good);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult Delete(string name)
        {
            var good = _context.ImportedGoods.FirstOrDefault(g => g.Name == name);
            if (good != null)
            {
                _context.ImportedGoods.Remove(good);
                _context.SaveChanges();

                TempData["DeleteMessage"] = $"Deleted \"{name}\" successfully!";
            }

            return RedirectToAction("Index");
        }


        [HttpGet]
        public IActionResult EditImportedGood(string name)
        {
            var good = _context.ImportedGoods.FirstOrDefault(g => g.Name == name);
            if (good == null) return NotFound();

            var model = new ImportedGoodViewModel
            {
                Name = good.Name,
                Quantity = good.Quantity,
                Cost = good.Cost,
                ArrivalDate = good.ArrivalDate,
                ImportSource = good.ImportSource
            };

            return View(model);
        }


        [HttpPost]
        public IActionResult EditImportedGood(ImportedGoodViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            var good = _context.ImportedGoods.FirstOrDefault(g => g.Name == model.Name);
            if (good == null) return NotFound();

            good.Quantity = model.Quantity;
            good.Cost = model.Cost;
            good.ArrivalDate = model.ArrivalDate;
            good.ImportSource = model.ImportSource;

            _context.SaveChanges();

            TempData["EditMessage"] = $"Updated \"{model.Name}\" successfully!";
            return RedirectToAction("Index");
        }

        public IActionResult ImportedGoodDetails(string name)
        {
            var good = _context.ImportedGoods.FirstOrDefault(g => g.Name == name);
            if (good == null)
                return NotFound();

            var model = new ImportedGoodViewModel
            {
                Name = good.Name,
                Quantity = good.Quantity,
                Cost = good.Cost,
                ArrivalDate = good.ArrivalDate,
                ImportSource = good.ImportSource
            };

            return View(model);
        }





    }


}
