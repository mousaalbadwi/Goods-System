using System;
using System.Collections.Generic;

namespace GoodsDistributionSystem.Domain.Entities
{
    public class Branch
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public string? City { get; set; }
        public string? Address { get; set; }
        public bool IsActive { get; set; }
        public string? ImagePath { get; set; } // Add this to store image path
    }
}
