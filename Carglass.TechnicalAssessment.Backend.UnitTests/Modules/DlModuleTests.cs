using Autofac;
using Carglass.TechnicalAssessment.Backend.BL.Repositories;
using Carglass.TechnicalAssessment.Backend.DL.Repositories;
using Carglass.TechnicalAssessment.Backend.Entities;
using Xunit;
using DlModule = Carglass.TechnicalAssessment.Backend.DL.Module;

namespace Carglass.TechnicalAssessment.Backend.UnitTests.Modules;

public class DlModuleTests
{
    [Fact]
    public void RegisterRepositories_ResolvesRepositoryAsSingleton()
    {
        var builder = new ContainerBuilder();
        builder.RegisterModule<DlModule>();
        using var container = builder.Build();

        var first = container.Resolve<ICrudRepository<Client>>();
        var second = container.Resolve<ICrudRepository<Client>>();

        Assert.IsType<InMemoryClientRepository>(first);
        Assert.Same(first, second);
    }
}
