using AutoMapper;
using Carglass.TechnicalAssessment.Backend.BL.Enums;
using Carglass.TechnicalAssessment.Backend.BL.Exceptions;
using Carglass.TechnicalAssessment.Backend.BL.Repositories;
using Carglass.TechnicalAssessment.Backend.Dtos;
using Carglass.TechnicalAssessment.Backend.Entities;
using FluentValidation;

namespace Carglass.TechnicalAssessment.Backend.BL;

internal sealed class ClientAppService : IClientAppService
{
    private readonly ICrudRepository<Client> _clientRepository;
    private readonly IMapper _mapper;
    private readonly IValidator<ClientDto> _validator;

    public ClientAppService(
        ICrudRepository<Client> clientRepository,
        IMapper mapper,
        IValidator<ClientDto> validator)
    {
        _clientRepository = clientRepository;
        _mapper = mapper;
        _validator = validator;
    }

    public async Task<IEnumerable<ClientDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var clients = await _clientRepository.GetAllAsync(cancellationToken);
        return _mapper.Map<IEnumerable<ClientDto>>(clients);
    }

    public async Task<ClientDto> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var client = await _clientRepository.GetByIdAsync(id, cancellationToken)
            ?? throw new AppException(ErrorCategory.NotFound, ErrorCodes.ClientNotFound, "No existe ningún cliente con este Id");

        return _mapper.Map<ClientDto>(client);
    }

    public async Task CreateAsync(ClientDto item, CancellationToken cancellationToken = default)
    {
        if (await _clientRepository.GetByIdAsync(item.Id, cancellationToken) is not null)
        {
            throw new AppException(ErrorCategory.Conflict, ErrorCodes.ClientAlreadyExists, "Ya existe un cliente con este Id");
        }

        await ValidateDtoAsync(item, cancellationToken);
        await EnsureDocNumIsUniqueAsync(item, cancellationToken: cancellationToken);

        var entity = _mapper.Map<Client>(item);
        await _clientRepository.CreateAsync(entity, cancellationToken);
    }

    public async Task UpdateAsync(ClientDto item, CancellationToken cancellationToken = default)
    {
        if (await _clientRepository.GetByIdAsync(item.Id, cancellationToken) is null)
        {
            throw new AppException(ErrorCategory.NotFound, ErrorCodes.ClientNotFound, "No existe ningún cliente con este Id");
        }

        await ValidateDtoAsync(item, cancellationToken);
        await EnsureDocNumIsUniqueAsync(item, item.Id, cancellationToken);

        var entity = _mapper.Map<Client>(item);
        await _clientRepository.UpdateAsync(entity, cancellationToken);
    }

    public async Task DeleteAsync(ClientDto item, CancellationToken cancellationToken = default)
    {
        var existing = await _clientRepository.GetByIdAsync(item.Id, cancellationToken)
            ?? throw new AppException(ErrorCategory.NotFound, ErrorCodes.ClientNotFound, "No existe ningún cliente con este Id");

        await _clientRepository.DeleteAsync(existing, cancellationToken);
    }

    private async Task EnsureDocNumIsUniqueAsync(
        ClientDto item,
        int? excludedClientId = null,
        CancellationToken cancellationToken = default)
    {
        var clients = await _clientRepository.GetAllAsync(cancellationToken);
        var isDuplicate = clients.Any(other =>
            (!excludedClientId.HasValue || other.Id != excludedClientId.Value)
            && string.Equals(other.DocNum, item.DocNum, StringComparison.OrdinalIgnoreCase));

        if (isDuplicate)
        {
            throw new AppException(
                ErrorCategory.Conflict,
                ErrorCodes.ClientDocNumAlreadyExists,
                "Ya existe un cliente con este número de documento");
        }
    }

    private async Task ValidateDtoAsync(ClientDto item, CancellationToken cancellationToken)
    {
        var validationResult = await _validator.ValidateAsync(item, cancellationToken);
        if (!validationResult.IsValid)
        {
            throw validationResult.ToAppException(
                "El cliente especificado no cumple los requisitos de validación.");
        }
    }
}
