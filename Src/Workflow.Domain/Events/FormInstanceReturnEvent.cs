using MediatR;
using Workflow.Domain.Model;

namespace Workflow.Domain.Events
{
    public class FormInstanceReturnEvent : INotification
    {
        public FormInstance FormInstance { get; set; } = null!;
        public WorkflowSubStageInstance? WorkflowSubStage { get; set; }
        public string Comment { get; set; } = "";
        public string StageName { get; set; } = null!;
        public string ActionName { get; set; } = null!;
        public User User { get; set; } = null!;

        public FormInstanceReturnEvent(string stageName, string comment, string actionName, User user, FormInstance formInstance, WorkflowSubStageInstance? workflowSubStage)
        {
            StageName = stageName;
            Comment = comment ?? "";
            ActionName = actionName;
            User = user;
            FormInstance = formInstance;
            WorkflowSubStage = workflowSubStage;
        }
    }
}
