namespace pos_backend.Models
{
    /// <summary>
    /// Unit types supported by the pharmacy POS system.
    /// </summary>
    public enum UnitType
    {
        Item = 0,
        Strip = 1,
        Box = 2,
        Dozen = 3
    }

    /// <summary>
    /// Represents a medicine in the pharmacy inventory.
    /// Supports unit-based stock management (items, strips, boxes, dozens).
    /// </summary>
    public class Medicine
    {
        public int Id { get; set; }

        // --- Identity ---
        public string Name { get; set; } = string.Empty;
        public string? GenericName { get; set; }
        public string? Category { get; set; }
        public string? Manufacturer { get; set; }
        public string? Description { get; set; }
        public string? Barcode { get; set; }

        // --- Pricing ---
        public decimal PurchasePrice { get; set; }
        public decimal SellingPrice { get; set; }

        // --- Unit Management ---
        // The unit type used to manage this medicine's stock
        public UnitType UnitType { get; set; } = UnitType.Item;

        // How many individual items are in one unit
        // e.g. 1 Box = 100 tablets → PiecesPerUnit = 100
        public int PiecesPerUnit { get; set; } = 1;

        // Stock stored in number of units (boxes, strips, dozens, or items)
        public int QuantityInUnits { get; set; }

        // Minimum stock level in units before a low-stock alert triggers
        public int MinStockLevel { get; set; } = 10;

        // --- Dates ---
        public DateTime ExpireDate { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        // --- Navigation ---
        public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();

        // --- Computed helpers (not stored in DB) ---
        /// <summary>Total individual pieces in stock = QuantityInUnits * PiecesPerUnit</summary>
        public int TotalPiecesInStock => QuantityInUnits * PiecesPerUnit;

        /// <summary>True when stock in units falls at or below MinStockLevel</summary>
        public bool IsLowStock => QuantityInUnits <= MinStockLevel;

        /// <summary>True when expiry date is within 30 days from today</summary>
        public bool IsExpiringSoon => ExpireDate <= DateTime.UtcNow.AddDays(30);

        /// <summary>True when expiry date has passed</summary>
        public bool IsExpired => ExpireDate < DateTime.UtcNow;
    }
}
