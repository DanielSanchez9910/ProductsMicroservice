namespace BusinessLogicLayer.DTO;

/// <summary>
/// Datos necesarios para actualizar un producto existente.
/// </summary>
public record ProductUpdateRequest(
    Guid ProductID,
    string? ProductName,
    string? Category,
    double? UnitPrice,
    int? QuantityInStock);
