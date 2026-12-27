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

    public IEnumerable<ClientDto> GetAll()
    {
        var clients = _clientRepository.GetAll();
        return _mapper.Map<IEnumerable<ClientDto>>(clients);
    }

    public ClientDto GetById(int id)
    {
        var client = _clientRepository.GetById(id)
            ?? throw new AppException(ErrorCategory.NotFound, ErrorCodes.ClientNotFound, "No existe ningún cliente con este Id");

        return _mapper.Map<ClientDto>(client);
    }

    public void Create(ClientDto item)
    {
        if (_clientRepository.GetById(item.Id) is not null)
        {
            throw new AppException(ErrorCategory.Conflict, ErrorCodes.ClientAlreadyExists, "Ya existe un cliente con este Id");
        }

        ValidateDto(item);
        EnsureDocNumIsUnique(item);

        var entity = _mapper.Map<Client>(item);
        _clientRepository.Create(entity);
    }

    public void Update(ClientDto item)
    {
        if (_clientRepository.GetById(item.Id) is null)
        {
            throw new AppException(ErrorCategory.NotFound, ErrorCodes.ClientNotFound, "No existe ningún cliente con este Id");
        }

        ValidateDto(item);
        EnsureDocNumIsUnique(item, item.Id);

        var entity = _mapper.Map<Client>(item);
        _clientRepository.Update(entity);
    }

    public void Delete(ClientDto item)
    {
        var existing = _clientRepository.GetById(item.Id)
            ?? throw new AppException(ErrorCategory.NotFound, ErrorCodes.ClientNotFound, "No existe ningún cliente con este Id");

        _clientRepository.Delete(existing);
    }

    private void EnsureDocNumIsUnique(ClientDto item, int? excludedClientId = null)
    {
        var isDuplicate = _clientRepository.GetAll().Any(other =>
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

    private void ValidateDto(ClientDto item)
    {
        var validationResult = _validator.Validate(item);
        if (!validationResult.IsValid)
        {
            throw validationResult.ToAppException(
                "El cliente especificado no cumple los requisitos de validación.");
        }
    }
}
