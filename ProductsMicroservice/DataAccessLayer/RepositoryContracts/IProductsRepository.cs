using System.Linq.Expressions;
using DataAccessLayer.Entities;

namespace DataAccessLayer.RepositoryContracts;

/// <summary>
/// Contrato del repositorio de productos (operaciones CRUD).
/// </summary>
public interface IProductsRepository
{
    /// <summary>Obtiene todos los productos.</summary>
    Task<IEnumerable<Product>> GetProducts();

    /// <summary>Obtiene los productos que cumplen una condición.</summary>
    Task<IEnumerable<Product>> GetProductsByCondition(Expression<Func<Product, bool>> conditionExpression);

    /// <summary>Obtiene un solo producto que cumple una condición (o null si no existe).</summary>
    Task<Product?> GetProductByCondition(Expression<Func<Product, bool>> conditionExpression);

    /// <summary>Agrega un producto nuevo. Devuelve el producto agregado, o null si falló.</summary>
    Task<Product?> AddProduct(Product product);

    /// <summary>Actualiza un producto existente. Devuelve el producto actualizado, o null si no existe.</summary>
    Task<Product?> UpdateProduct(Product product);

    /// <summary>Elimina un producto por su ID. Devuelve true si se eliminó.</summary>
    Task<bool> DeleteProduct(Guid productID);
}
