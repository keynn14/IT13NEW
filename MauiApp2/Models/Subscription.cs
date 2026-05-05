using System;

namespace MauiApp2.Models
{
    public class Subscription
    {
        public int Id { get; set; }
        public int TenantId { get; set; }
        public string TenantName { get; set; } = string.Empty; // For joining
        public string PlanName { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string Status { get; set; } = "Active";
        public DateTime PaymentDate { get; set; } = DateTime.Now;
    }
}
