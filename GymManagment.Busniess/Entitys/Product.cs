 using System;
using System.Collections.Generic;
using System.Text;

namespace GymManagment.Busniess.Entitys
{
    public class Product : BaseEntity
    {
        public string Name { get; set; } = null!;

        public decimal Price { get; set; }

        public int StockQuantity { get; set; }
        public int CategoryId { get; set; }
        public Category Category { get; set; } = null!;
        public ICollection<LowStockAlert> LowStockAlerts { get; set; } = [];

    }
}
