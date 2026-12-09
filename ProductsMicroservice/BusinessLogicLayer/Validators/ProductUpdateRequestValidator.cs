using BusinessLogicLayer.DTO;
using FluentValidation;

namespace BusinessLogicLayer.Validators;

/// <summary>
/// Reglas de validación para actualizar un producto.
/// </summary>
public class ProductUpdateRequestValidator : AbstractValidator<ProductUpdateRequest>
{
    public ProductUpdateRequestValidator()
    {
        RuleFor(temp => temp.ProductID)
            .NotEmpty().WithMessage("El ID del producto es obligatorio.");

        RuleFor(temp => temp.ProductName)
            .NotEmpty().WithMessage("El nombre del producto es obligatorio.")
            .MaximumLength(100).WithMessage("El nombre del producto no puede superar 100 caracteres.");

        RuleFor(temp => temp.Category)
            .NotEmpty().WithMessage("La categoría es obligatoria.")
            .MaximumLength(100).WithMessage("La categoría no puede superar 100 caracteres.");

        RuleFor(temp => temp.UnitPrice)
            .InclusiveBetween(0, double.MaxValue)
            .WithMessage("El precio unitario debe ser mayor o igual a 0.")
            .When(temp => temp.UnitPrice.HasValue);

        RuleFor(temp => temp.QuantityInStock)
            .InclusiveBetween(0, int.MaxValue)
            .WithMessage("La cantidad en inventario debe ser mayor o igual a 0.")
            .When(temp => temp.QuantityInStock.HasValue);
    }
}
