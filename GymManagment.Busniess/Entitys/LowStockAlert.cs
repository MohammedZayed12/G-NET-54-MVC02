 
namespace GymManagment.Busniess.Entitys
{
    public class LowStockAlert : BaseEntity
    {
        public int ProductId { get; set; }

        public int StockAtDetection { get; set; }

        public DateTime CreatedAtUtc { get; set; }

        public DateTime? ResolvedAtUtc { get; set; }
         public Product Product { get; set; } = null!;
    }
}
