namespace pos_backend.Models
{
    /// <summary>
    /// Represents a complete sales order (one transaction at the counter).
    /// One Order has many OrderItems.
    /// </summary>
    public class Order
    {
        public int Id { get; set; }

        // Human-readable invoice number e.g. "INV-20260513-0001"
        public string InvoiceNumber { get; set; } = string.Empty;

        public DateTime OrderDate { get; set; } = DateTime.UtcNow;

        // Subtotal before discount
        public decimal SubTotal { get; set; }

        // Optional discount amount (not percentage)
        public decimal Discount { get; set; } = 0;

        // Grand total = SubTotal - Discount
        public decimal GrandTotal { get; set; }

        // Cash tendered by customer
        public decimal AmountPaid { get; set; }

        // Change = AmountPaid - GrandTotal
        public decimal Change => AmountPaid - GrandTotal;

        public string? Notes { get; set; }

        // Status: Completed, Cancelled, Pending
        public string Status { get; set; } = "Completed";

        // Navigation: items in this order
        public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
    }
}
