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

    public async Task<IEnumerable<ProductDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var products = await _productRepository.GetAllAsync(cancellationToken);
        return _mapper.Map<IEnumerable<ProductDto>>(products);
    }

    public async Task<ProductDto> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var product = await _productRepository.GetByIdAsync(id, cancellationToken)
            ?? throw new AppException(ErrorCategory.NotFound, ErrorCodes.ProductNotFound, "No existe ningún producto con este Id");

        return _mapper.Map<ProductDto>(product);
    }

    public async Task CreateAsync(ProductDto item, CancellationToken cancellationToken = default)
    {
        if (await _productRepository.GetByIdAsync(item.Id, cancellationToken) is not null)
        {
            throw new AppException(ErrorCategory.Conflict, ErrorCodes.ProductAlreadyExists, "Ya existe un producto con este Id");
        }

        await ValidateDtoAsync(item, cancellationToken);

        var entity = _mapper.Map<Product>(item);
        await _productRepository.CreateAsync(entity, cancellationToken);
    }

    public async Task UpdateAsync(ProductDto item, CancellationToken cancellationToken = default)
    {
        if (await _productRepository.GetByIdAsync(item.Id, cancellationToken) is null)
        {
            throw new AppException(ErrorCategory.NotFound, ErrorCodes.ProductNotFound, "No existe ningún producto con este Id");
        }

        await ValidateDtoAsync(item, cancellationToken);

        var entity = _mapper.Map<Product>(item);
        await _productRepository.UpdateAsync(entity, cancellationToken);
    }

    public async Task DeleteAsync(ProductDto item, CancellationToken cancellationToken = default)
    {
        var existing = await _productRepository.GetByIdAsync(item.Id, cancellationToken)
            ?? throw new AppException(ErrorCategory.NotFound, ErrorCodes.ProductNotFound, "No existe ningún producto con este Id");

        await _productRepository.DeleteAsync(existing, cancellationToken);
    }

    private async Task ValidateDtoAsync(ProductDto item, CancellationToken cancellationToken)
    {
        var validationResult = await _validator.ValidateAsync(item, cancellationToken);
        if (!validationResult.IsValid)
        {
            throw validationResult.ToAppException(
                "El producto especificado no cumple los requisitos de validación.");
        }
    }
}
