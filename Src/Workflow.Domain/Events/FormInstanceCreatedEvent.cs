using MediatR;
using Workflow.Domain.Model;

namespace Workflow.Domain.Events
{
    public class FormInstanceCreatedEvent : INotification
    {
        public FormInstance FormInstance { get; set; } = null!;
        public string Comment { get; set; } = "";
        public string StageName { get; set; } = null!;
        public string ActionName { get; set; } = null!;
        public User User { get; set; } = null!;

        public FormInstanceCreatedEvent(string stageName, string actionName, string comment, User user, FormInstance formInstance)
        {
            StageName = stageName;
            ActionName = actionName;
            Comment = comment ?? "";
            User = user;
            FormInstance = formInstance;
        }
    }
}
