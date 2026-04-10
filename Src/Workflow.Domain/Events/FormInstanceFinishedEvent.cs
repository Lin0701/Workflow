using MediatR;
using Workflow.Domain.Model;

namespace Workflow.Domain.Events
{
    public class FormInstanceFinishedEvent : INotification
    {
        public FormInstance FormInstance { get; set; } = null!;
        public WorkflowSubStageInstance? WorkflowSubStage { get; set; }
        public string Comment { get; set; } = "";
        public string StageName { get; set; } = null!;
        public string ActionName { get; set; } = null!;

        public FormInstanceFinishedEvent(string stageName, string actionName, string comment, FormInstance formInstance, WorkflowSubStageInstance? workflowSubStage)
        {
            StageName = stageName;
            ActionName = actionName;
            Comment = comment ?? "";
            FormInstance = formInstance;
            WorkflowSubStage = workflowSubStage;
        }
    }
}
