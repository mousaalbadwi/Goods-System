using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GoodsDistributionSystem.Domain.Entities
{
    public class ExportedGood
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public Guid ImportedGoodId { get; set; } 
        public ImportedGood? ImportedGood { get; set; }


        public int BranchId { get; set; }

        public Branch Branch { get; set; } = null!;


        public DateTime ExportDate { get; set; }
        public int Quantity { get; set; }
        public decimal Profit { get; set; }

       
    }
}

