namespace BusinessLogicLayer.DTO;

/// <summary>
/// Datos que la API devuelve al cliente.
/// </summary>
public record ProductResponse(
    Guid ProductID,
    string? ProductName,
    string? Category,
    double? UnitPrice,
    int? QuantityInStock);
