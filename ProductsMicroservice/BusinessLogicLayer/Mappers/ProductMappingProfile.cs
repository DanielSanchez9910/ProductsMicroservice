using AutoMapper;
using BusinessLogicLayer.DTO;
using DataAccessLayer.Entities;

namespace BusinessLogicLayer.Mappers;

/// <summary>
/// Configuración de AutoMapper: convierte entre entidades y DTOs.
/// </summary>
public class ProductMappingProfile : Profile
{
    public ProductMappingProfile()
    {
        // Al agregar, el ID se genera en el servicio, por eso se ignora aquí
        CreateMap<ProductAddRequest, Product>()
            .ForMember(dest => dest.ProductID, opt => opt.Ignore());

        CreateMap<ProductUpdateRequest, Product>();

        CreateMap<Product, ProductResponse>();
    }
}
