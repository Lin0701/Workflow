namespace Workflow.Domain.Model
{
    public class WorkflowStageHistory : Entity<long>
    {
        public virtual FormInstance FormInstance { get; private set; } = null!;

        public virtual WorkflowSubStageInstance? WorkflowSubStageInstance { get; private set; }

        public string Comment { get; private set; } = null!;

        public string StageName { get; private set; } = null!;

        public string ActionName { get; private set; } = null!;

        public string ApproverJson { get; private set; } = null!;

        public virtual User CRUser { get; private set; } = null!;

        public DateTime CRDate { get; set; }

        public WorkflowStageHistory() { }

        public WorkflowStageHistory(long id, string comment, string stageName, string actionName, string approverJson, User crUser, WorkflowSubStageInstance? workflowSubStage = null) : base(id)
        {
            var now = DateTime.Now;

            Comment = comment;
            StageName = stageName;
            ActionName = actionName;
            ApproverJson = approverJson;
            WorkflowSubStageInstance = workflowSubStage;
            CRUser = crUser;
            CRDate = now;
        }
    }
}
