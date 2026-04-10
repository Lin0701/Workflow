using Workflow.Domain.Model;

namespace Workflow.Infrastructure
{
    public class TIASDAL : ITIASDAL
    {
        private string _connectString;

        public TIASDAL(string connectString)
        {
            this._connectString = connectString;
        }
    }

    public class MockTIASDAL : ITIASDAL
    {
        public MockTIASDAL()
        {
        }

        public Task AddWSMainAsync(int id, long leaveTypeId, int vcHour, int mdUserId, CancellationToken cancellationToken)
        {
            return Task.CompletedTask;
        }

        public Task ReduceWSMainAsync(int id, long leaveTypeId, int vcHour, int mdUserId, CancellationToken cancellationToken)
        {
            return Task.CompletedTask;
        }

        public Task UpdateWSItemAsync(int employeeId, DateTime startDate, DateTime endDate, CancellationToken cancellationToken)
        {
            return Task.CompletedTask;
        }
    }
}
