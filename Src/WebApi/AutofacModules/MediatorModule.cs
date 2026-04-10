using Autofac;
using Workflow.Application;
using Workflow.Application.Behaviors;
using Workflow.Infrastructure.Services;
using FluentValidation;
using MediatR;
using System.Reflection;

namespace Webapi.AutofacModules
{
    public class MediatorModule : Autofac.Module
    {
        protected override void Load(ContainerBuilder builder)
        {
            builder.RegisterAssemblyTypes(typeof(IMediator).GetTypeInfo().Assembly)
                .AsImplementedInterfaces();

            //Register all the Command classes(they implement IRequestHandler) in assembly holding the Commands
            builder.RegisterAssemblyTypes(typeof(ApplicationAssembly).GetTypeInfo().Assembly)
                .AsClosedTypesOf(typeof(IRequestHandler<,>));

            builder.RegisterType<MailSetting>().AsSelf().SingleInstance();

            foreach (var t in typeof(ApplicationAssembly)
                .GetTypeInfo().Assembly.GetTypes()
                .Where(c => !c.IsInterface && c.IsGenericTypeDefinition && c.GetInterfaces()
                    .Any(x => x.IsGenericType && x.GetGenericTypeDefinition() == typeof(IRequestHandler<,>))
                )
            )
            {
                builder.RegisterGeneric(t).As(typeof(IRequestHandler<,>));
            }

            // Register the DomainEventHandler classes (they implement INotificationHandler<>) in assembly holding the Domain Events
            builder.RegisterAssemblyTypes(typeof(ApplicationAssembly).GetTypeInfo().Assembly)
                .AsClosedTypesOf(typeof(INotificationHandler<>));

            builder
                .RegisterAssemblyTypes(typeof(ApplicationAssembly).GetTypeInfo().Assembly)
                .Where(t => t.IsClosedTypeOf(typeof(IValidator<>)))
                .AsImplementedInterfaces();

            builder.Register<ServiceFactory>(context =>
            {
                var componentContext = context.Resolve<IComponentContext>();
                return t =>
                {
                    return componentContext.Resolve(t);
                };
            });

            builder.RegisterGeneric(typeof(LoggingBehavior<,>)).As(typeof(IPipelineBehavior<,>));
            builder.RegisterGeneric(typeof(ValidatorBehavior<,>)).As(typeof(IPipelineBehavior<,>));
            builder.RegisterGeneric(typeof(TransactionBehaviour<,>)).As(typeof(IPipelineBehavior<,>));            
        }
    }
}
