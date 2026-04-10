using GraphQL;
using GraphQL.EntityFramework;
using GraphQL.Types;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Workflow.Application.Queries.Queries.GraphQL
{
    public static class GraphQLStartupExtensionsMethods
    {
        public static IServiceCollection AddGraphQL(this IServiceCollection services, IConfiguration configuration)
        {
            EfGraphQLConventions.RegisterInContainer<WorkflowQueryContext>(services);
            EfGraphQLConventions.RegisterConnectionTypesInContainer(services);

            foreach (var type in GetGraphQLTypes())
            {
                services.AddSingleton(type);
            }

            services.AddSingleton<IDocumentExecuter, EfDocumentExecuter>();
            services.AddSingleton<ISchema, Application.Queries.GraphQL.Schema>();

            return services;
        }
        private static IEnumerable<Type> GetGraphQLTypes()
        {
            return typeof(QueriesAssembly).Assembly
                .GetTypes()
                .Where(x => !x.IsAbstract && (typeof(IObjectGraphType).IsAssignableFrom(x) || typeof(IInputObjectGraphType).IsAssignableFrom(x) || typeof(IInterfaceGraphType).IsAssignableFrom(x) || typeof(EnumerationGraphType).IsAssignableFrom(x)));
        }
    }
}
