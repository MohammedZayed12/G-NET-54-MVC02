namespace GymManagment.Busniess.Entitys
{
    public class AppNotification : BaseEntity
    {
        public string UserId { get; set; } = null!;
        public string Type { get; set; } = null!;
        public string Payload { get; set; } = null!;
        public DateTime? ReadAt { get; set; }
    }
}
