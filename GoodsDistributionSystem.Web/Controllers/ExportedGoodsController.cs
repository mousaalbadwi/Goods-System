// ExportedGoodsController.cs
using GoodsDistributionSystem.Domain.Entities;
using GoodsDistributionSystem.Persistence.Contexts;
using GoodsDistributionSystem.Web.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace GoodsDistributionSystem.Web.Controllers
{
    public class ExportedGoodsController : Controller
    {
        private readonly AppDbContext _context;

        public ExportedGoodsController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var exportedGoods = _context.ExportedGoods
                .Include(e => e.ImportedGood)
                .Include(e => e.Branch)
                .Select(e => new ExportedGoodViewModel
                {
                    Id = e.Id,
                    ImportedGoodId = e.ImportedGoodId,
                    ImportedGoodName = e.ImportedGood != null ? e.ImportedGood.Name : string.Empty,
                    BranchId = e.BranchId,
                    BranchName = e.Branch != null ? e.Branch.Name : string.Empty,
                    ExportDate = e.ExportDate,
                    Quantity = e.Quantity,
                    Profit = e.Profit
                })
                .ToList();

            return View("ExportedGoodsList", exportedGoods);
        }

        [HttpGet]
        public IActionResult AddExportedGood()
        {
            var model = new ExportedGoodViewModel();
            PopulateDropdowns(model);
            return View(model);
        }

        [HttpPost]
        public IActionResult AddExportedGood(ExportedGoodViewModel model)
        {
            if (!ModelState.IsValid)
            {
                PopulateDropdowns(model);
                return View(model);
            }

            var importedGood = _context.ImportedGoods.FirstOrDefault(g => g.Id == model.ImportedGoodId);

            if (importedGood == null)
            {
                ModelState.AddModelError("", "البضاعة المستوردة غير موجودة.");
            }
            else if (importedGood.Quantity < model.Quantity)
            {
                ModelState.AddModelError("Quantity", "الكمية المصدرة تتجاوز الكمية المتوفرة.");
            }

            if (!ModelState.IsValid)
            {
                PopulateDropdowns(model);
                return View(model);
            }

            importedGood.Quantity -= model.Quantity;

            var exportedGood = new ExportedGood
            {
                Id = Guid.NewGuid(),
                ImportedGoodId = model.ImportedGoodId,
                BranchId = model.BranchId,
                ExportDate = model.ExportDate,
                Quantity = model.Quantity,
                Profit = model.Profit
            };

            _context.ExportedGoods.Add(exportedGood);
            _context.SaveChanges();

            return RedirectToAction("Index");
        }

        private void PopulateDropdowns(ExportedGoodViewModel model)
        {
            model.BranchList = _context.Branches
                .Select(b => new SelectListItem
                {
                    Value = b.Id.ToString(),
                    Text = b.Name
                }).ToList();

            model.ImportedGoodsList = _context.ImportedGoods
                .Select(g => new SelectListItem
                {
                    Value = g.Id.ToString(),
                    Text = g.Name
                }).ToList();
        }
    }
}
