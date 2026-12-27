using AutoMapper;
using Carglass.TechnicalAssessment.Backend.BL.Enums;
using Carglass.TechnicalAssessment.Backend.BL.Exceptions;
using Carglass.TechnicalAssessment.Backend.BL.Repositories;
using Carglass.TechnicalAssessment.Backend.Dtos;
using Carglass.TechnicalAssessment.Backend.Entities;
using FluentValidation;

namespace Carglass.TechnicalAssessment.Backend.BL;

internal sealed class ProductAppService : IProductAppService
{
    private readonly ICrudRepository<Product> _productRepository;
    private readonly IMapper _mapper;
    private readonly IValidator<ProductDto> _validator;

    public ProductAppService(
        ICrudRepository<Product> productRepository,
        IMapper mapper,
        IValidator<ProductDto> validator)
    {
        _productRepository = productRepository;
        _mapper = mapper;
        _validator = validator;
    }

    public IEnumerable<ProductDto> GetAll()
    {
        var products = _productRepository.GetAll();
        return _mapper.Map<IEnumerable<ProductDto>>(products);
    }

    public ProductDto GetById(int id)
    {
        var product = _productRepository.GetById(id)
            ?? throw new AppException(ErrorCategory.NotFound, ErrorCodes.ProductNotFound, "No existe ningún producto con este Id");

        return _mapper.Map<ProductDto>(product);
    }

    public void Create(ProductDto item)
    {
        if (_productRepository.GetById(item.Id) is not null)
        {
            throw new AppException(ErrorCategory.Conflict, ErrorCodes.ProductAlreadyExists, "Ya existe un producto con este Id");
        }

        ValidateDto(item);

        var entity = _mapper.Map<Product>(item);
        _productRepository.Create(entity);
    }

    public void Update(ProductDto item)
    {
        if (_productRepository.GetById(item.Id) is null)
        {
            throw new AppException(ErrorCategory.NotFound, ErrorCodes.ProductNotFound, "No existe ningún producto con este Id");
        }

        ValidateDto(item);

        var entity = _mapper.Map<Product>(item);
        _productRepository.Update(entity);
    }

    public void Delete(ProductDto item)
    {
        var existing = _productRepository.GetById(item.Id)
            ?? throw new AppException(ErrorCategory.NotFound, ErrorCodes.ProductNotFound, "No existe ningún producto con este Id");

        _productRepository.Delete(existing);
    }

    private void ValidateDto(ProductDto item)
    {
        var validationResult = _validator.Validate(item);
        if (!validationResult.IsValid)
        {
            throw validationResult.ToAppException(
                "El producto especificado no cumple los requisitos de validación.");
        }
    }
}
