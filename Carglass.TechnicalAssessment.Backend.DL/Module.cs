using Autofac;
using System.Reflection;

namespace Carglass.TechnicalAssessment.Backend.DL;

public sealed class Module : Autofac.Module
{
    protected override void Load(ContainerBuilder builder)
    {
        RegisterRepositories(builder);
    }

    private static void RegisterRepositories(ContainerBuilder builder)
    {
        // Repositorios en singleton para que el estado sobreviva
        // mientras la aplicación está lanzada.
        builder.RegisterAssemblyTypes(Assembly.GetExecutingAssembly())
            .Where(x => !x.IsAbstract && !x.IsInterface && x.Name.EndsWith("Repository"))
            .AsImplementedInterfaces()
            .SingleInstance();
    }
}