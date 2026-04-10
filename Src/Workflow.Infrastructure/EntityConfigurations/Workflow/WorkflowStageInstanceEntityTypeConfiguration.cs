using Workflow.Domain.Model;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Workflow.Infrastructure.EntityConfigurations
{
    class WorkflowStageInstanceEntityTypeConfiguration : IEntityTypeConfiguration<WorkflowStageInstance>
    {
        public void Configure(EntityTypeBuilder<WorkflowStageInstance> configuration)
        {
            configuration.ToTable("WorkflowStageInstance");
            configuration.HasKey(x => x.Id);

            configuration.Property(x => x.Id)
                .ValueGeneratedNever();

            configuration.Property(x => x.StageName)
                .IsUnicode(true)
                .HasMaxLength(50);

            configuration.Property(x => x.StageType)
                .IsUnicode(true)
                .HasMaxLength(2);

            configuration.Property(x => x.TargetStageType)
                .IsUnicode(true)
                .HasMaxLength(20);

            configuration.Property(x => x.ApprovalType)
                .IsUnicode(true)
                .HasMaxLength(5);

            configuration.HasMany(x => x.WorkflowSubStageInstances)
                .WithOne(x => x.WorkflowStageInstance)
                .HasForeignKey("WorkflowStageInstanceId");

            #region Description

            configuration.HasComment("關卡實例");

            configuration.Property(x => x.Id)
               .HasComment("索引");

            configuration.Property(x => x.StageName)
                .HasComment("關卡名稱");

            configuration.Property(x => x.StageOrder)
                .HasComment("關卡代碼");
            #endregion

        }
    }
}
