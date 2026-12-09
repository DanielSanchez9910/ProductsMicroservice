namespace BusinessLogicLayer.DTO;

/// <summary>
/// Datos necesarios para agregar un producto nuevo.
/// </summary>
public record ProductAddRequest(
    string? ProductName,
    string? Category,
    double? UnitPrice,
    int? QuantityInStock);
