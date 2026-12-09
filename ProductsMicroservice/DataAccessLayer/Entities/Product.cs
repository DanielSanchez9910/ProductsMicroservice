using System.ComponentModel.DataAnnotations;

namespace DataAccessLayer.Entities;

/// <summary>
/// Entidad que representa un producto en la base de datos (tabla Products).
/// </summary>
public class Product
{
    /// <summary>Clave primaria (GUID).</summary>
    [Key]
    public Guid ProductID { get; set; }

    public string? ProductName { get; set; }

    public string? Category { get; set; }

    /// <summary>Precio unitario. Puede ser nulo.</summary>
    public double? UnitPrice { get; set; }

    /// <summary>Cantidad disponible en inventario. Puede ser nula.</summary>
    public int? QuantityInStock { get; set; }
}
