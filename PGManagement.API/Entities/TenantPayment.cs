namespace PGManagement.API.Entities
{
    public class TenantPayment
    {
        public int TenantPaymentId { get; set; }
        public int TenantId { get; set; }
        public Tenant Tenant { get; set; }

        public string Month { get; set; } 
        public decimal RentAmount { get; set; }
        public decimal ElectricityAmount { get; set; }
        public decimal OtherCharges { get; set; }
        public decimal TotalAmount { get; set; }

        public bool IsPaid { get; set; }
        public DateTime? PaidDate { get; set; }
    }
}
