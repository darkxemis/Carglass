using Autofac;
using Carglass.TechnicalAssessment.Backend.Dtos;
using FluentValidation;
using Xunit;
using DtosModule = Carglass.TechnicalAssessment.Backend.Dtos.Module;

namespace Carglass.TechnicalAssessment.Backend.UnitTests.Modules;

public class DtosModuleTests
{
    [Fact]
    public void RegisterValidators_ResolvesValidatorByConvention()
    {
        var builder = new ContainerBuilder();
        builder.RegisterModule<DtosModule>();
        using var container = builder.Build();

        var validator = container.Resolve<IValidator<ClientDto>>();

        Assert.IsType<ClientDtoValidator>(validator);
    }

    [Fact]
    public void RegisterValidators_ReturnsNewInstanceEachTime()
    {
        var builder = new ContainerBuilder();
        builder.RegisterModule<DtosModule>();
        using var container = builder.Build();

        var first = container.Resolve<IValidator<ClientDto>>();
        var second = container.Resolve<IValidator<ClientDto>>();

        Assert.NotSame(first, second);
    }
}
