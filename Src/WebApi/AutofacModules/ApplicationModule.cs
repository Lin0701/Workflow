using Autofac;
using Workflow.Application;
using Workflow.Application.BackgroundServices;
using Workflow.Application.Queries;
using Workflow.Domain;
using Workflow.Infrastructure;
using Workflow.Infrastructure.Services;
using FluentValidation;
using IdGen;
using System.Reflection;

namespace Webapi.AutofacModules
{
    public class ApplicationModule : Autofac.Module
    {
        public ApplicationModule()
        {
        }

        protected override void Load(ContainerBuilder builder)
        {
            var generator = new IdGenerator(0);
            builder.RegisterInstance(generator).As<IdGenerator>();

            
            builder.RegisterType<MailSetting>().AsSelf().SingleInstance();

            builder.RegisterAssemblyTypes(typeof(DomainAssembly).GetTypeInfo().Assembly)
             .Where(t => t.Name.EndsWith("Service"))
             .AsSelf();

            builder.RegisterAssemblyTypes(typeof(QueriesAssembly).GetTypeInfo().Assembly)
             .Where(t => t.Name.EndsWith("Queries"))
             .AsImplementedInterfaces();

            builder
                .RegisterAssemblyTypes(typeof(QueriesAssembly).GetTypeInfo().Assembly)
                .Where(t => t.IsClosedTypeOf(typeof(IValidator<>)))
                .AsImplementedInterfaces();

            builder
               .RegisterAssemblyTypes(typeof(ApplicationAssembly).GetTypeInfo().Assembly)
               .Where(t => typeof(ITaskJob).IsAssignableFrom(t))
               .AsSelf();
        }
    }
}
