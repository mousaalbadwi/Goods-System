using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace GoodsDistributionSystem.Web.Models
{
    public class ExportedGoodViewModel
    {
        public Guid Id { get; set; }

        [Required]
        public Guid ImportedGoodId { get; set; }
        public string? ImportedGoodName { get; set; }

        [Required]
        public int BranchId { get; set; }

        public string? BranchName { get; set; }

        [Required]
        public DateTime ExportDate { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Quantity must be greater than 0")]
        public int Quantity { get; set; }

        [Range(0, double.MaxValue, ErrorMessage = "Profit must be positive")]
        public decimal Profit { get; set; }

        public List<SelectListItem> BranchList { get; set; } = new();
        public List<SelectListItem> ImportedGoodsList { get; set; } = new();

    }
}
