using FluentValidation;

namespace Carglass.TechnicalAssessment.Backend.Dtos;

public sealed class ClientDtoValidator : AbstractValidator<ClientDto>
{
    private const string NifPattern = @"^[0-9]{8}[A-Za-z]\z";

    public ClientDtoValidator()
    {
        RuleFor(x => x.Id)
            .NotEqual(default(int))
            .WithMessage("El Id del cliente es necesario.")
            .WithErrorCode(ErrorCodes.ClientIdRequired);

        RuleFor(x => x.DocType)
            .IsInEnum()
            .WithMessage("El tipo de documento no es válido.")
            .WithErrorCode(ErrorCodes.ClientDocTypeInvalid);

        RuleFor(x => x.DocNum)
            .NotEmpty()
            .WithMessage("El número de documento es necesario.")
            .WithErrorCode(ErrorCodes.ClientDocNumRequired)
            .MaximumLength(12)
            .WithMessage("El número de documento tiene una longitud máxima de 12 caracteres.")
            .WithErrorCode(ErrorCodes.ClientDocNumTooLong);

        // El formato de NIF solo se exige si el tipo de documento es "nif".
        // Para NIE y CIF no se aplica.
        When(x => x.DocType == DocType.nif
                  && !string.IsNullOrWhiteSpace(x.DocNum), () =>
        {
            RuleFor(x => x.DocNum)
                .Matches(NifPattern)
                .WithMessage("El número de documento no cumple el formato de NIF (8 dígitos y 1 letra).")
                .WithErrorCode(ErrorCodes.ClientDocNumInvalidNif);
        });

        RuleFor(x => x.Email)
            .NotEmpty()
            .WithMessage("El email es necesario.")
            .WithErrorCode(ErrorCodes.ClientEmailRequired)
            .EmailAddress()
            .WithMessage("El email no cumple el formato adecuado.")
            .WithErrorCode(ErrorCodes.ClientEmailInvalid);

        // ... More validations (It is not necessary to create them)
    }
}
