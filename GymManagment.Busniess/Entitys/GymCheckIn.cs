namespace GymManagment.Busniess.Entitys
{
    public class GymCheckIn : BaseEntity
    {
        public int MemberId { get; set; }
        public Member Member { get; set; } = null!;
        public int BranchId { get; set; }
        public Branch Branch { get; set; } = null!;
        public DateTime CheckInAt { get; set; }
        public string? ScannedByUserId { get; set; }

        public static GymCheckIn Record(int memberId, int branchId, DateTime when, string? scannedByUserId, bool hasActiveMembership, bool alreadyCheckedInToday)
        {
            if (!hasActiveMembership)
                throw new InvalidOperationException("This member does not have an active subscription for today.");

            if (alreadyCheckedInToday)
                throw new InvalidOperationException("This member is already checked in today.");

            return new GymCheckIn
            {
                MemberId = memberId,
                BranchId = branchId,
                CheckInAt = when,
                ScannedByUserId = scannedByUserId,
                CreatedAt = when
            };
        }
    }
}
