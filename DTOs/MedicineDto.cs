using System.ComponentModel.DataAnnotations;
using pos_backend.Models;

namespace pos_backend.DTOs
{
/// <summary>
/// DTO used when creating or updating a medicine.
/// </summary>
public class MedicineDto
{
[Required]
[MaxLength(200)]
public string Name { get; set; } = string.Empty;

    [MaxLength(200)]
    public string? GenericName { get; set; }

    [MaxLength(100)]
    public string? Category { get; set; }

    [MaxLength(200)]
    public string? Manufacturer { get; set; }

    [MaxLength(1000)]
    public string? Description { get; set; }

    [MaxLength(100)]
    public string? Barcode { get; set; }

    [Range(0, double.MaxValue)]
    public decimal PurchasePrice { get; set; }

    [Range(0.01, double.MaxValue)]
    public decimal SellingPrice { get; set; }

    public UnitType UnitType { get; set; } = UnitType.Item;

    [Range(1, int.MaxValue)]
    public int PiecesPerUnit { get; set; } = 1;

    [Range(0, int.MaxValue)]
    public int QuantityInUnits { get; set; }

    [Range(0, int.MaxValue)]
    public int MinStockLevel { get; set; } = 10;

    public DateTime ExpireDate { get; set; }
}

/// <summary>
/// DTO returned to frontend.
/// Includes computed properties.
/// </summary>
public class MedicineResponseDto
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;
    public string? GenericName { get; set; }
    public string? Category { get; set; }
    public string? Manufacturer { get; set; }
    public string? Description { get; set; }
    public string? Barcode { get; set; }

    public decimal PurchasePrice { get; set; }
    public decimal SellingPrice { get; set; }

    public string UnitType { get; set; } = string.Empty;
    public int UnitTypeId { get; set; }

    public int PiecesPerUnit { get; set; }
    public int QuantityInUnits { get; set; }
    public int TotalPiecesInStock { get; set; }

    public int MinStockLevel { get; set; }

    public bool IsLowStock { get; set; }
    public bool IsExpiringSoon { get; set; }
    public bool IsExpired { get; set; }

    public DateTime ExpireDate { get; set; }

    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }

    public static MedicineResponseDto FromMedicine(Medicine m) => new()
    {
        Id = m.Id,
        Name = m.Name,
        GenericName = m.GenericName,
        Category = m.Category,
        Manufacturer = m.Manufacturer,
        Description = m.Description,
        Barcode = m.Barcode,
        PurchasePrice = m.PurchasePrice,
        SellingPrice = m.SellingPrice,
        UnitType = m.UnitType.ToString(),
        UnitTypeId = (int)m.UnitType,
        PiecesPerUnit = m.PiecesPerUnit,
        QuantityInUnits = m.QuantityInUnits,
        TotalPiecesInStock = m.TotalPiecesInStock,
        MinStockLevel = m.MinStockLevel,
        IsLowStock = m.IsLowStock,
        IsExpiringSoon = m.IsExpiringSoon,
        IsExpired = m.IsExpired,
        ExpireDate = m.ExpireDate,
        CreatedAt = m.CreatedAt,
        UpdatedAt = m.UpdatedAt
    };
}

}
