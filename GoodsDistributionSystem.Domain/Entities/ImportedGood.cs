using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GoodsDistributionSystem.Domain.Entities
{
    public class ImportedGood
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string? Name { get; set; }
        public int Quantity { get; set; }
        public decimal Cost { get; set; }
        public DateTime ArrivalDate { get; set; }
        public string? ImportSource { get; set; }
   

        public ICollection<ExportedGood>? ExportedGoods { get; set; }
    }
}

