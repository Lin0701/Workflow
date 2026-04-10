using Workflow.Domain.Model;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Workflow.Infrastructure.EntityConfigurations
{
    class WorkflowSubStageInstanceEntityTypeConfiguration : IEntityTypeConfiguration<WorkflowSubStageInstance>
    {
        public void Configure(EntityTypeBuilder<WorkflowSubStageInstance> configuration)
        {
            configuration.ToTable("WorkflowSubStageInstance");
            configuration.HasKey(x => x.Id);

            configuration.Property(x => x.Id)
                .ValueGeneratedNever();

            configuration.Property(x => x.SubStageName)
                .IsUnicode(true)
                .HasMaxLength(50);

            configuration.Property(x => x.ApprovalRulesJson)
                .IsUnicode(true);

            configuration.Property(x => x.ApproversJson)
                .IsUnicode(true);

            configuration.Property(x => x.FieldPermissionsJson);

            #region Description

            configuration.HasComment("子關卡實例");

            configuration.Property(x => x.Id)
               .HasComment("索引");

            configuration.Property(x => x.SubStageName)
                .HasComment("子關卡名稱");

            configuration.Property(x => x.ReviewLevel)
                .HasComment("子關卡簽核等級");

            configuration.Property(x => x.ActionNumber)
                .HasComment("子關卡操作按鈕");

            configuration.Property(x => x.ApproversJson)
                .HasComment("審核人Json");

            configuration.Property(x => x.FieldPermissionsJson)
                .HasComment("欄位權限Json");

            configuration.Property(x => x.ApprovalRulesJson)
                .HasComment("關卡規則Json");

            #endregion

        }
    }
}
