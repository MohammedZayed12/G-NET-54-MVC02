 using GymManagment.Busniess.Enum;
 

namespace GymManagment.Busniess.Entitys
{
    public class HealthRecord : BaseEntity
    {
        public decimal Height { get; set; }
        public decimal Weight { get; set; }
        public BloodType BloodType { get; set; }
        public int memberid { get; set; }
        public Member member { get; set; } = null!;
    }
}
