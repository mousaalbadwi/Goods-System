using System.ComponentModel.DataAnnotations;

namespace GoodsDistributionSystem.Web.Models
{
    public class ImportedGoodViewModel
    {
        [Required(ErrorMessage = "Good name is required")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Quantity is required")]
        [Range(1, int.MaxValue, ErrorMessage = "Quantity must be at least 1")]
        public int Quantity { get; set; }

        [Required(ErrorMessage = "Cost is required")]
        [Range(0.01, double.MaxValue, ErrorMessage = "Cost must be positive")]
        public decimal Cost { get; set; }

        [Required(ErrorMessage = "Arrival date is required")]
        [DataType(DataType.Date)]
        public DateTime ArrivalDate { get; set; }

        [Required(ErrorMessage = "Import source is required")]
        public string ImportSource { get; set; } = string.Empty;
    }
}
