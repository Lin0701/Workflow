using MediatR;
using Workflow.Domain.Model;

namespace Workflow.Domain.Events
{
    public class FormInstanceCanceledEvent : INotification
    {
        public FormInstance FormInstance { get; set; } = null!;
        public WorkflowSubStageInstance? WorkflowSubStage { get; set; }
        public string Comment { get; set; } = "";
        public string StageName { get; set; } = null!;
        public string ActionName { get; set; } = null!;
        public User User { get; set; } = null!;

        public FormInstanceCanceledEvent(string stageName, string actionName, string comment, User user, FormInstance formInstance, WorkflowSubStageInstance? workflowSubStage = null)
        {
            StageName = stageName;
            ActionName = actionName;
            Comment = comment ?? "";
            User = user;
            FormInstance = formInstance;
            WorkflowSubStage = workflowSubStage;
        }
    }
}
