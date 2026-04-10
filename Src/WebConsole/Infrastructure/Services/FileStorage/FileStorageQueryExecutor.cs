using GraphQL.EntityFramework.Client;

namespace WebConsole.Infrastructure.Services.Leave
{
    public interface IFileStorageQueryExecutor : IQueryExecutor
    {
    }
    
    public class FileStorageQueryExecutor : QueryExecutor, IFileStorageQueryExecutor
    {
        public FileStorageQueryExecutor(HttpClient client)
            : base(client, "api/graphql")
        {
        }
    }
}
