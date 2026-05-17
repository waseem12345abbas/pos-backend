namespace pos_backend.DTOs
{
// ─────────────────────────────────────────────────────────────
// ORDER REQUEST DTOs
// ─────────────────────────────────────────────────────────────

public class CreateOrderDto
{
    public decimal Discount { get; set; } = 0;

    public decimal AmountPaid { get; set; }

    public string? Notes { get; set; }

    public List<CreateOrderItemDto> Items { get; set; } = new();
}

public class CreateOrderItemDto
{
    public int MedicineId { get; set; }

    // Quantity in individual pieces/tablets/items
    public int QuantityInPieces { get; set; }
}

// ─────────────────────────────────────────────────────────────
// ORDER RESPONSE DTOs
// ─────────────────────────────────────────────────────────────

public class OrderResponseDto
{
    public int Id { get; set; }

    public string InvoiceNumber { get; set; } = string.Empty;

    public DateTime OrderDate { get; set; }

    public decimal SubTotal { get; set; }

    public decimal Discount { get; set; }

    public decimal GrandTotal { get; set; }

    public decimal AmountPaid { get; set; }

    public decimal Change { get; set; }

    public string Status { get; set; } = string.Empty;

    public string? Notes { get; set; }

    public List<OrderItemResponseDto> Items { get; set; } = new();
}

public class OrderItemResponseDto
{
    public int Id { get; set; }

    public int MedicineId { get; set; }

    public string MedicineName { get; set; } = string.Empty;

    public int QuantitySoldInPieces { get; set; }

    public decimal UnitPricePerPiece { get; set; }

    public decimal LineTotal { get; set; }
}

}
