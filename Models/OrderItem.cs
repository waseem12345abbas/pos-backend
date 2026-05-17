namespace pos_backend.Models
{
    /// <summary>
    /// Represents one line item in an Order.
    /// Tracks how many units/pieces were sold of a specific Medicine.
    /// </summary>
    public class OrderItem
    {
        public int Id { get; set; }

        // FK → Order
        public int OrderId { get; set; }
        public Order Order { get; set; } = null!;

        // FK → Medicine
        public int MedicineId { get; set; }
        public Medicine Medicine { get; set; } = null!;

        // Snapshot of medicine name at time of sale (in case medicine is deleted later)
        public string MedicineName { get; set; } = string.Empty;

        // Quantity sold expressed in PIECES (individual units), not boxes/strips.
        // e.g. sold 2 tablets → QuantitySoldInPieces = 2
        public int QuantitySoldInPieces { get; set; }

        // Unit price per piece at time of sale (snapshot)
        public decimal UnitPricePerPiece { get; set; }

        // Line total = QuantitySoldInPieces * UnitPricePerPiece
        public decimal LineTotal => QuantitySoldInPieces * UnitPricePerPiece;
    }
}
