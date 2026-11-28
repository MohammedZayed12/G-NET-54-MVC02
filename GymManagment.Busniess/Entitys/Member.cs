 namespace GymManagment.Busniess.Entitys
{
    public class Member : User
    {
        public string photo { get; set; } = null!;
        public DateTime joindate { get; set; }
        public HealthRecord healthRecord { get; set; } = null!;
        public string? ApplicationUserId { get; set; }
        public ApplicationUser? ApplicationUser { get; set; }
        public ICollection<Booking> bookings { get; set; } = [];

        public ICollection<MemberShip>? memberShips { get; set; }


    }
}
