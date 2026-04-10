namespace Workflow.Domain.Model
{
    public class FormTemplate : Entity<long>
    {
        public virtual Department Department { get; set; } = null!;

        public string FormTemplateName { get; set; } = null!;

        public string Description { get; set; } = null!;

        public string Version { get; set; } = null!;

        public string? FieldJson { get; set; }

        public string? WorkflowJson { get; set; }

        public int Status { get; set; }

        public DateTime CRDate { get; private set; }

        public virtual User CRUser { get; private set; } = null!;

        public DateTime MDDate { get; private set; }

        public virtual User MDUser { get; private set; } = null!;

        public FormTemplate() { }

        public FormTemplate(
            long id,
            string formTemplateName,
            string description,
            string version,
            int status,
            Department department,
            User crUser
        ) : base(id)
        {
            var now = DateTime.Now;

            FormTemplateName = formTemplateName;
            Description = description;
            Version = version;
            Status = status;
            Department = department;
            CRDate = now;
            CRUser = crUser;
            MDDate = now;
            MDUser = crUser;
        }

        public void Update(
            string formTemplateName,
            string description,
            string version,
            int status,
            Department department,
            User mdUser)
        {
            var now = DateTime.Now;

            FormTemplateName = formTemplateName;
            Description = description;
            Version = version;
            Status = status;
            Department = department;
            MDDate = now;
            MDUser = mdUser;
        }

        public void Delete(User mdUser)
        {
            var now = DateTime.Now;

            Status = 0;
            MDDate = now;
            MDUser = mdUser;
        }

        public void AddFiedJson(User mdUser, string fieldJson)
        { 
            var now = DateTime.Now;

            FieldJson = fieldJson;
            MDDate = now;
            MDUser = mdUser;
        }

        public void AddWorkflowJson(User mdUser, string workflowJson)
        {
            var now = DateTime.Now;

            WorkflowJson = workflowJson;
            MDDate = now;
            MDUser = mdUser;
        }
    }
}
