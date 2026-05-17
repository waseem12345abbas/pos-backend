namespace pos_backend.DTOs
{
public class DashboardStatsDto
{
public int TotalMedicines { get; set; }
    public int TotalStockUnits { get; set; }

    public long TotalStockPieces { get; set; }

    public int LowStockCount { get; set; }

    public int ExpiredCount { get; set; }

    public int ExpiringSoonCount { get; set; }

    public decimal TodaySales { get; set; }

    public int TodayOrderCount { get; set; }

    public decimal MonthlySales { get; set; }

    public int MonthlyOrderCount { get; set; }

    public List<RecentSaleDto> RecentSales { get; set; } = new();

    public List<LowStockAlertDto> LowStockAlerts { get; set; } = new();

    public List<ExpiryAlertDto> ExpiryAlerts { get; set; } = new();

    public List<MonthlySalesChartDto> MonthlySalesChart { get; set; } = new();
}

public class RecentSaleDto
{
    public int OrderId { get; set; }

    public string InvoiceNumber { get; set; } = string.Empty;

    public DateTime OrderDate { get; set; }

    public decimal GrandTotal { get; set; }

    public int ItemCount { get; set; }
}

public class LowStockAlertDto
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public int QuantityInUnits { get; set; }

    public int MinStockLevel { get; set; }

    public string UnitType { get; set; } = string.Empty;
}

public class ExpiryAlertDto
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public DateTime ExpireDate { get; set; }

    public bool IsExpired { get; set; }
}

public class MonthlySalesChartDto
{
    public int Year { get; set; }

    public int Month { get; set; }

    public string MonthName { get; set; } = string.Empty;

    public decimal TotalSales { get; set; }

    public int OrderCount { get; set; }
}

}
