using System.ComponentModel;
using Workflow.Domain.Events;

namespace Workflow.Domain.Model
{
    public enum StageOrderType
    {
        送出申請 = 1,
        結案 = 1000,
        取消 = 1100,
        駁回 = 1200
    }

    public class FormInstance : Entity<long>
    {
        public virtual Department Department { get; set; } = null!;

        public virtual FormTemplate FormTemplate { get; set; } = null!;

        public string FormName { get; set; } = null!;

        public string FormNo { get; set; } = null!;

        public string Description { get; set; } = null!;

        public string Version { get; set; } = null!;

        public int StageOrder { get; set; }

        public DateTime CRDate { get; private set; }

        public virtual User CRUser { get; private set; } = null!;

        public DateTime MDDate { get; private set; }

        public virtual User MDUser { get; private set; } = null!;

        public int Status { get; set; }

        public bool IsFinished { get; set; }

        public virtual IList<FieldInstance> FieldInstances { get; private set; } = null!;

        public virtual IList<WorkflowStageInstance> WorkflowStageInstances { get; private set; } = null!;

        public virtual IList<WorkflowStageHistory> WorkflowStageHistorys { get; private set; } = null!;

        public FormInstance() { }

        public FormInstance
        (
            long id, string formTemplateName, string formNo, string description, string version, User crUser, Department department, FormTemplate formTemplate

        ) : base(id)
        {
            var now = DateTime.Now;

            FormTemplate = formTemplate;
            FormName = formTemplateName;
            FormNo = formNo;
            Description = description;
            Version = version;
            CRDate = now;
            MDDate = now;
            CRUser = crUser;
            MDUser = crUser;
            StageOrder = 1;
            Status = 1;
            Department = department;
            FieldInstances = new List<FieldInstance>();
            WorkflowStageInstances = new List<WorkflowStageInstance>();
            WorkflowStageHistorys = new List<WorkflowStageHistory>();

            AddDomainEvent(new FormInstanceCreatedEvent("草稿", "建立表單", "", crUser, this));
        }

        public void AddFieldInstance(FieldInstance item)
        {
            FieldInstances.Add(item);
        }

        public void AddWorkflowStageInstance(WorkflowStageInstance item)
        {
            WorkflowStageInstances.Add(item);
        }

        public void AddWorkflowStageHistory(WorkflowStageHistory workflowStageHistory)
        {
            WorkflowStageHistorys.Add(workflowStageHistory);
        }

        public void RemoveFieldInstance(FieldInstance item)
        {
            FieldInstances.Remove(item);
        }

        public void RemoveWorkflowStageInstance(WorkflowStageInstance item)
        {
            WorkflowStageInstances.Remove(item);
        }

        public void SetStageOrder(int stageOrder, User user)
        {
            StageOrder = stageOrder;
            MDDate = DateTime.Now;
            MDUser = user;
        }

        public void Apply(string currentStageName, string comment, User user)
        {
            var actionName = StageOrderType.GetName(StageOrderType.送出申請) ?? "";

            AddDomainEvent(new FormInstanceApplyEvent(currentStageName, actionName, comment, user, this, null));
        }

        public void Canceled(string currentStageName, string comment, User user)
        {
            SetStageOrder((int)StageOrderType.取消, user);
            IsFinished = true;

            var actionName = ReviewStatusType.GetName(ReviewStatusType.Cancel) ?? "";

            AddDomainEvent(new FormInstanceCanceledEvent(currentStageName, actionName, comment, user, this));
        }

        public void Finished(string comment)
        {
            StageOrder = (int)StageOrderType.結案;
            IsFinished = true;

            var actionName = StageOrderType.GetName(StageOrderType.結案) ?? "";

            AddDomainEvent(new FormInstanceFinishedEvent("結案", actionName, comment, this, null));
        }

        public void Rejected(User user)
        {
            SetStageOrder((int)StageOrderType.駁回, user);
            IsFinished = true;
        }

        public void Modify(User user)
        {
            MDDate = DateTime.Now;
            MDUser = user;
        }

        public void ResetHistory(User user)
        {
            var historys = WorkflowStageHistorys
                .Where(x => x.StageName == "草稿" && x.ActionName == "建立表單")
                .ToList();

            WorkflowStageHistorys = historys;
            MDDate = DateTime.Now;
            MDUser = user;
        }
    }
}
