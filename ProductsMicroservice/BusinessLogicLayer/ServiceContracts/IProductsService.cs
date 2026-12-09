using System.Linq.Expressions;
using BusinessLogicLayer.DTO;
using DataAccessLayer.Entities;

namespace BusinessLogicLayer.ServiceContracts;

/// <summary>
/// Contrato del servicio de productos (lógica de negocio).
/// </summary>
public interface IProductsService
{
    /// <summary>Devuelve todos los productos.</summary>
    Task<List<ProductResponse?>> GetProducts();

    /// <summary>Devuelve los productos que cumplen una condición.</summary>
    Task<List<ProductResponse?>> GetProductsByCondition(Expression<Func<Product, bool>> conditionExpression);

    /// <summary>Devuelve un producto que cumple una condición (o null).</summary>
    Task<ProductResponse?> GetProductByCondition(Expression<Func<Product, bool>> conditionExpression);

    /// <summary>Agrega un producto nuevo.</summary>
    Task<ProductResponse?> AddProduct(ProductAddRequest productAddRequest);

    /// <summary>Actualiza un producto existente.</summary>
    Task<ProductResponse?> UpdateProduct(ProductUpdateRequest productUpdateRequest);

    /// <summary>Elimina un producto por su ID.</summary>
    Task<bool> DeleteProduct(Guid productID);
}
