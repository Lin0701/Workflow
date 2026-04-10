namespace Workflow.Domain.Model
{
    public class WorkflowStageInstance : Entity<long>
    {
        public virtual FormInstance FormInstance { get; private set; } = null!;
        public string StageName { get; set; } = null!;
        public string StageType { get; set; } = null!;
        public int StageOrder { get; set; }
        public string TargetStageType { get; set; } = null!;
        public string ApprovalType { get; set; } = null!;
        public int? TargetStageOrder { get; set; }
        public virtual IList<WorkflowSubStageInstance> WorkflowSubStageInstances { get; private set; } = null!;

        public WorkflowStageInstance() { }

        public WorkflowStageInstance
        (
            long id, 
            string stageName, 
            string stageType,
            int stageOrder, 
            string targetStageType,
            string approvalType,
            int? targetStageOrder
        ) : base(id) 
        {
            StageName = stageName;
            StageType = stageType;
            StageOrder = stageOrder;
            TargetStageType = targetStageType;
            ApprovalType = approvalType;
            TargetStageOrder = targetStageOrder;
            WorkflowSubStageInstances = new List<WorkflowSubStageInstance>();
        }

        public void AddSubStage(WorkflowSubStageInstance item)
        {
            WorkflowSubStageInstances.Add(item);
        }

        public void Update
        (
            string stageName,
            string stageType,
            int stageOrder,
            string targetStageType,
            string approvalType,
            int? targetStageOrder
        )
        {
            StageName = stageName;
            StageType = stageType;
            StageOrder = stageOrder;
            TargetStageType = targetStageType;
            ApprovalType = approvalType;
            TargetStageOrder = targetStageOrder;
        }

        public void RemoveSubStage(WorkflowSubStageInstance item)
        {
            WorkflowSubStageInstances.Remove(item);
        }

        public void ReviewStatusInit()
        {
            foreach (var item in WorkflowSubStageInstances)
            {
                item.SetReviewStatus(ReviewStatusType.Pending);
            }
        }
    }
}
