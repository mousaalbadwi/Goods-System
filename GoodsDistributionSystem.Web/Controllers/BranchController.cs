using Microsoft.AspNetCore.Mvc;
using GoodsDistributionSystem.Web.Models;
using GoodsDistributionSystem.Persistence.Contexts;
using GoodsDistributionSystem.Domain.Entities;

namespace GoodsDistributionSystem.Web.Controllers
{
    public class BranchController : Controller
    {
        private readonly AppDbContext _context;

        public BranchController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index(string search = "", string cityFilter = "", string statusFilter = "")
        {
            var branchesQuery = _context.Branches.AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                branchesQuery = branchesQuery.Where(b =>
                    b.Name.Contains(search) ||
                    b.City.Contains(search) ||
                    b.Address.Contains(search));
            }

            if (!string.IsNullOrWhiteSpace(cityFilter))
            {
                branchesQuery = branchesQuery.Where(b => b.City == cityFilter);
            }

            if (!string.IsNullOrWhiteSpace(statusFilter))
            {
                bool isActive = statusFilter == "Active";
                branchesQuery = branchesQuery.Where(b => b.IsActive == isActive);
            }

            var viewModelList = branchesQuery
                .Select(b => new BranchViewModel
                {
                    Id = b.Id,
                    Name = b.Name,
                    City = b.City,
                    Address = b.Address,
                    IsActive = b.IsActive,
                    ImagePath = b.ImagePath
                })
                .ToList();

            ViewBag.Cities = _context.Branches.Select(b => b.City).Distinct().ToList();
            ViewBag.Search = search;
            ViewBag.CityFilter = cityFilter;
            ViewBag.StatusFilter = statusFilter;

            return View("BranchesList", viewModelList);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(BranchViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            // حفظ الصورة
            if (model.ImageFile != null && model.ImageFile.Length > 0)
            {
                var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images/branches");
                Directory.CreateDirectory(uploadsFolder);

                var uniqueFileName = Guid.NewGuid().ToString() + Path.GetExtension(model.ImageFile.FileName);
                var filePath = Path.Combine(uploadsFolder, uniqueFileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    model.ImageFile.CopyTo(stream);
                }

                model.ImagePath = "/images/branches/" + uniqueFileName;
            }

            var branch = new Branch
            {
                Name = model.Name,
                City = model.City,
                Address = model.Address,
                IsActive = model.IsActive,
                ImagePath = model.ImagePath
            };

            _context.Branches.Add(branch);
            _context.SaveChanges();

            TempData["Success"] = "Branch added successfully!";
            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            var branch = _context.Branches.FirstOrDefault(b => b.Id == id);
            if (branch == null)
                return NotFound();

            var model = new BranchViewModel
            {
                Id = branch.Id,
                Name = branch.Name,
                City = branch.City,
                Address = branch.Address,
                IsActive = branch.IsActive,
                ImagePath = branch.ImagePath
            };

            return View(model);
        }

        [HttpPost]
        public IActionResult Edit(BranchViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var branch = _context.Branches.FirstOrDefault(b => b.Id == model.Id);
            if (branch == null)
                return NotFound();

            // تحديث البيانات
            branch.Name = model.Name;
            branch.City = model.City;
            branch.Address = model.Address;
            branch.IsActive = model.IsActive;

            // إذا تم رفع صورة جديدة
            if (model.ImageFile != null && model.ImageFile.Length > 0)
            {
                var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images/branches");
                Directory.CreateDirectory(uploadsFolder);

                var uniqueFileName = Guid.NewGuid().ToString() + Path.GetExtension(model.ImageFile.FileName);
                var filePath = Path.Combine(uploadsFolder, uniqueFileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    model.ImageFile.CopyTo(stream);
                }

                branch.ImagePath = "/images/branches/" + uniqueFileName;
            }

            _context.SaveChanges();

            TempData["Success"] = "Branch updated successfully!";
            return RedirectToAction("Index");
        }



        [HttpPost]
        public IActionResult Delete(int id)
        {
            var branch = _context.Branches.FirstOrDefault(b => b.Id == id);
            if (branch == null)
                return NotFound();

            _context.Branches.Remove(branch);
            _context.SaveChanges();

            TempData["Success"] = "Branch deleted successfully!";
            return RedirectToAction("Index");
        }






    }
}
