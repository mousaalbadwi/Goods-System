namespace GoodsDistributionSystem.Web.Models
{
    public class BranchViewModel
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public string?  City { get; set; }
        public string? Address { get; set; }
        public bool IsActive { get; set; }

        public IFormFile? ImageFile { get; set; }
        public string? ImagePath { get; set; } // مكان حفظ الصورة لاحقاً
    }
}
