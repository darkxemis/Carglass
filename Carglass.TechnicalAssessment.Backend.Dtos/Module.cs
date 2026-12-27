using Autofac;
using FluentValidation;
using System.Reflection;

namespace Carglass.TechnicalAssessment.Backend.Dtos;

public sealed class Module : Autofac.Module
{
    protected override void Load(ContainerBuilder builder)
    {
        RegisterValidators(builder);
    }

    private static void RegisterValidators(ContainerBuilder builder)
    {
        // Cualquier clase *Validator del proyecto se registra como IValidator<T>.
        // Así no hay que tocar este módulo al añadir validadores nuevos.
        builder.RegisterAssemblyTypes(Assembly.GetExecutingAssembly())
            .Where(x => !x.IsAbstract && !x.IsInterface && x.Name.EndsWith("Validator"))
            .AsClosedTypesOf(typeof(IValidator<>))
            .InstancePerDependency();
    }
}