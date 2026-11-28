namespace GymManagment.Busniess.Entitys
{
    public class PaymentRecord : BaseEntity
    {
        public const string Pending = "pending";
        public const string Paid = "paid";
        public const string Failed = "failed";
        public const string Refunded = "refunded";

        public int? MemberId { get; set; }
        public Member? Member { get; set; }
        public int PlanId { get; set; }
        public Plan Plan { get; set; } = null!;
        public decimal Amount { get; set; }
        public string Status { get; set; } = Pending;
        public string Method { get; set; } = "Paymob";
        public string? ReceiptNumber { get; set; }
        public string? ProviderReference { get; set; }
        public DateTime? PaidAt { get; set; }

        public void MarkPaid(string method, string? receiptNumber, DateTime paidAt)
        {
            if (Status == Paid)
                return;

            if (Status == Refunded)
                throw new InvalidOperationException("A refunded payment cannot be marked as paid.");

            Status = Paid;
            Method = method;
            ReceiptNumber = receiptNumber;
            PaidAt = paidAt;
            UpdatedAt = paidAt;
        }
    }
}
