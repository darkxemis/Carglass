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
    private readonly ICrudRepository<Client> theData;
    private readonly IMapper magicalClassChanger;
    private readonly IValidator<ClientDto> allIsCorrectHere;

    public ClientAppService(
        ICrudRepository<Client> theData,
        IMapper magicalClassChanger,
        IValidator<ClientDto> allIsCorrectHere)
    {
        this.theData = theData;
        this.magicalClassChanger = magicalClassChanger;
        this.allIsCorrectHere = allIsCorrectHere;
    }

    public IEnumerable<ClientDto> GetAll()
    {
        var moneySpenders = theData.GetAll();
        return magicalClassChanger.Map<IEnumerable<ClientDto>>(moneySpenders);
    }

    public ClientDto GetById(int id)
    {
        var theOne = theData.GetById(id)
            ?? throw new AppException(ErrorCategory.NotFound, ErrorCodes.ClientNotFound, "No existe ningún cliente con este Id");

        return magicalClassChanger.Map<ClientDto>(theOne);
    }

    public void Create(ClientDto newMoney)
    {
        if (null != theData.GetById(newMoney.Id))
        {
            throw new AppException(ErrorCategory.Conflict, ErrorCodes.ClientAlreadyExists, "Ya existe un cliente con este Id");
        }

        ValidateDto(newMoney);

        var entity = magicalClassChanger.Map<Client>(newMoney);
        theData.Create(entity);
    }

    public void Update(ClientDto aBitOfMakeup)
    {
        if (null == theData.GetById(aBitOfMakeup.Id))
        {
            throw new AppException(ErrorCategory.NotFound, ErrorCodes.ClientNotFound, "No existe ningún cliente con este Id");
        }

        ValidateDto(aBitOfMakeup);

        var entity = magicalClassChanger.Map<Client>(aBitOfMakeup);
        theData.Update(entity);
    }

    public void Delete(ClientDto byebyee)
    {
        var existing = theData.GetById(byebyee.Id)
            ?? throw new AppException(ErrorCategory.NotFound, ErrorCodes.ClientNotFound, "No existe ningún cliente con este Id");

        theData.Delete(existing);
    }

    private void ValidateDto(ClientDto item)
    {
        var validationResult = allIsCorrectHere.Validate(item);
        if (!validationResult.IsValid)
        {
            throw validationResult.ToAppException(
                "El cliente especificado no cumple los requisitos de validación.");
        }
    }
}
