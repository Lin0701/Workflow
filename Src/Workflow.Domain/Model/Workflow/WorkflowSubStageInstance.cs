using System.ComponentModel;
using Workflow.Domain.Events;

namespace Workflow.Domain.Model
{
    public enum ReviewStatusType
    {
        [Description("待簽核")]
        Pending = 0,
        [Description("核准")]
        Approve = 1,
        [Description("跳過")]
        Skip = 2,
        [Description("取消")]
        Cancel = 3,
        [Description("退回")]
        Return = 4,
        [Description("駁回")]
        Reject = 5,
    }

    public class WorkflowSubStageInstance : Entity<long>
    {
        public virtual WorkflowStageInstance WorkflowStageInstance { get; private set; } = null!;
        public virtual IList<WorkflowStageHistory> WorkflowStageHistoys { get; private set; } = null!;
        public string SubStageName { get; private set; } = null!;
        public int ReviewLevel { get; private set; }
        public int ActionNumber { get; private set; }
        public bool EmailNotify { get; private set; }
        public bool TeamPlusNotify { get; private set; }
        public string ApproversJson { get; private set; } = null!;
        public string ApprovalRulesJson { get; private set; } = null!;
        public string FieldPermissionsJson { get; private set; } = null!;
        public int ReviewStatus { get; private set; }

        public WorkflowSubStageInstance() { }

        public WorkflowSubStageInstance
        (
            long id, 
            string subStageName, 
            int reviewLevel, 
            int actionNumber, 
            bool emailNotify, 
            bool teamPlusNotify,
            string approversJson,
            string approvalRulesJson,
            string fieldPermissionsJson
        ) : base(id) 
        {
            SubStageName = subStageName;
            ReviewLevel = reviewLevel;
            ActionNumber = actionNumber;
            EmailNotify = emailNotify;
            TeamPlusNotify = teamPlusNotify;
            ApproversJson = approversJson;
            ApprovalRulesJson = approvalRulesJson;
            FieldPermissionsJson = fieldPermissionsJson;
        }

        public void Update
        (
            string subStageName,
            int reviewLevel,
            int actionNumber,
            bool emailNotify,
            bool teamPlusNotify,
            string approversJson,
            string approvalRulesJson,
            string fieldPermissionsJson
        )
        {
            SubStageName = subStageName;
            ReviewLevel = reviewLevel;
            ActionNumber = actionNumber;
            EmailNotify = emailNotify;
            TeamPlusNotify = teamPlusNotify;
            ApproversJson = approversJson;
            ApprovalRulesJson = approvalRulesJson;
            FieldPermissionsJson = fieldPermissionsJson;
        }

        public void SetReviewStatus(ReviewStatusType reviewStatus)
        {
            ReviewStatus = (int)reviewStatus;
        }

        public void Approve(FormInstance formInstance, string currentStageName, string actionName, string comment, User user)
        {
            SetReviewStatus(ReviewStatusType.Approve);
            AddDomainEvent(new FormInstanceApprovedEvent(currentStageName, comment, actionName, user, formInstance, this));
        }

        public void Return(FormInstance formInstance, string currentStageName, string actionName, string comment, int returnType, User user)
        {
            SetReviewStatus(ReviewStatusType.Return);
            AddDomainEvent(new FormInstanceReturnEvent(currentStageName, comment, actionName, user, formInstance, this));
        }

        public void Reject(FormInstance formInstance, string currentStageName, string actionName, string comment, User user)
        {
            SetReviewStatus(ReviewStatusType.Reject);
            AddDomainEvent(new FormInstanceRejectedEvent(currentStageName, actionName, comment, user, formInstance, this));
        }
    }
}
