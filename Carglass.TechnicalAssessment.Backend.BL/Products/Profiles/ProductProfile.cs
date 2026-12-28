using AutoMapper;
using Carglass.TechnicalAssessment.Backend.Dtos;
using Carglass.TechnicalAssessment.Backend.Entities;

namespace Carglass.TechnicalAssessment.Backend.BL.Products.Profiles;

public sealed class ProductProfile : Profile
{
    public ProductProfile()
    {
        // Entity to Dto
        CreateMap<Product, ProductDto>();

        // Dto to Entity
        CreateMap<ProductDto, Product>();
    }
}
