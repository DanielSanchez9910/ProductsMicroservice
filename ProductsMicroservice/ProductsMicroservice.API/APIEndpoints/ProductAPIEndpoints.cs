using BusinessLogicLayer.DTO;
using BusinessLogicLayer.ServiceContracts;
using FluentValidation;
using FluentValidation.Results;

namespace ProductsMicroservice.API.APIEndpoints;

/// <summary>
/// Endpoints (Minimal API) para administrar productos.
/// </summary>
public static class ProductAPIEndpoints
{
    public static IEndpointRouteBuilder MapProductAPIEndpoints(this IEndpointRouteBuilder app)
    {
        RouteGroupBuilder products = app.MapGroup("/api/products").WithTags("Products");

        // GET /api/products -> todos los productos
        products.MapGet("/", async (IProductsService productsService) =>
        {
            List<ProductResponse?> allProducts = await productsService.GetProducts();
            return Results.Ok(allProducts);
        });

        // GET /api/products/search/product-id/{productId} -> producto por ID
        products.MapGet("/search/product-id/{productId:guid}", async (IProductsService productsService, Guid productId) =>
        {
            ProductResponse? product = await productsService.GetProductByCondition(temp => temp.ProductID == productId);

            return product == null ? Results.NotFound() : Results.Ok(product);
        });

        // GET /api/products/products/search/{searchString} -> búsqueda "contiene" por nombre o categoría
        // (ruta exacta indicada en la tarea)
        products.MapGet("/products/search/{searchString}", SearchProducts);

        // Ruta equivalente más corta: /api/products/search/{searchString}
        products.MapGet("/search/{searchString}", SearchProducts);

        // POST /api/products -> agregar producto
        products.MapPost("/", async (
            IProductsService productsService,
            IValidator<ProductAddRequest> productAddRequestValidator,
            ProductAddRequest productAddRequest) =>
        {
            // Valida los datos; si no son válidos, responde 400 con los errores
            ValidationResult validationResult = await productAddRequestValidator.ValidateAsync(productAddRequest);
            if (!validationResult.IsValid)
            {
                return Results.ValidationProblem(validationResult.ToDictionary());
            }

            ProductResponse? addedProduct = await productsService.AddProduct(productAddRequest);
            if (addedProduct == null)
            {
                return Results.Problem("No se pudo agregar el producto.");
            }

            return Results.Created($"/api/products/search/product-id/{addedProduct.ProductID}", addedProduct);
        });

        // PUT /api/products -> actualizar producto
        products.MapPut("/", async (
            IProductsService productsService,
            IValidator<ProductUpdateRequest> productUpdateRequestValidator,
            ProductUpdateRequest productUpdateRequest) =>
        {
            ValidationResult validationResult = await productUpdateRequestValidator.ValidateAsync(productUpdateRequest);
            if (!validationResult.IsValid)
            {
                return Results.ValidationProblem(validationResult.ToDictionary());
            }

            ProductResponse? updatedProduct = await productsService.UpdateProduct(productUpdateRequest);
            if (updatedProduct == null)
            {
                return Results.NotFound("No se encontró el producto que se quiere actualizar.");
            }

            return Results.Ok(updatedProduct);
        });

        // DELETE /api/products/{productId} -> eliminar producto
        products.MapDelete("/{productId:guid}", async (IProductsService productsService, Guid productId) =>
        {
            bool isDeleted = await productsService.DeleteProduct(productId);

            return isDeleted
                ? Results.Ok(true)
                : Results.NotFound("No se encontró el producto que se quiere eliminar.");
        });

        return app;
    }

    /// <summary>
    /// Busca productos cuyo nombre o categoría contengan el texto indicado.
    /// </summary>
    private static async Task<IResult> SearchProducts(IProductsService productsService, string searchString)
    {
        List<ProductResponse?> productsByName = await productsService.GetProductsByCondition(
            temp => temp.ProductName != null && temp.ProductName.Contains(searchString));

        List<ProductResponse?> productsByCategory = await productsService.GetProductsByCondition(
            temp => temp.Category != null && temp.Category.Contains(searchString));

        // Une los dos resultados sin repetir productos
        List<ProductResponse?> result = productsByName
            .Union(productsByCategory)
            .ToList();

        return Results.Ok(result);
    }
}
