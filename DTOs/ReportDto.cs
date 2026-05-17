namespace pos_backend.DTOs
{
public class SalesReportDto
{
public DateTime From { get; set; }

    public DateTime To { get; set; }

    public decimal TotalRevenue { get; set; }

    public decimal TotalCost { get; set; }

    public decimal TotalProfit { get; set; }

    public int TotalOrders { get; set; }

    public int TotalPiecesSold { get; set; }

    public List<OrderResponseDto> Orders { get; set; } = new();

    public List<TopMedicineDto> TopMedicines { get; set; } = new();
}

public class TopMedicineDto
{
    public int MedicineId { get; set; }

    public string MedicineName { get; set; } = string.Empty;

    public int TotalPiecesSold { get; set; }

    public decimal TotalRevenue { get; set; }
}

}
