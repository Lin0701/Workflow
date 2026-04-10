using Workflow.Domain.Model;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Workflow.Infrastructure.EntityConfigurations
{
    class WorkflowStageHistoryEntityTypeConfiguration
        : IEntityTypeConfiguration<WorkflowStageHistory>
    {
        public void Configure(EntityTypeBuilder<WorkflowStageHistory> configuration)
        {
            configuration.ToTable("WorkflowStageHistory");

            configuration.HasKey(x => x.Id);

            configuration.Property(x => x.Id)
                .HasComment("索引")
                .ValueGeneratedNever();

            configuration.Property(x => x.Comment)
                .HasComment("簽核意見")
                .IsUnicode(true)
                .HasMaxLength(255);

            configuration.Property(x => x.ActionName)
                .HasComment("簽核動作")
                .IsUnicode(true)
                .HasMaxLength(10);

            configuration.Property(x => x.StageName)
                .HasComment("關卡名稱")
                .IsUnicode(true)
                .HasMaxLength(50);

            configuration.Property(x => x.ApproverJson)
                .HasComment("簽核人Json")
                .IsUnicode(true)
                .HasMaxLength(200);

            //configuration.HasOne(x => x.WorkflowSubStageInstance)
            //    .WithMany()
            //    .HasForeignKey("WorkflowSubStageInstanceId")
            //    .OnDelete(DeleteBehavior.NoAction);

            #region Index

            configuration.HasIndex("FormInstanceId", "CRUserId");

            #endregion

            #region Description

            configuration.HasComment("表單簽核歷程");

            configuration.Property(x => x.Id)
               .HasComment("索引");

            configuration.Property(x => x.CRDate)
                .HasComment("建立時間");

            configuration.Property("FormInstanceId")
                .HasComment("表單實例索引");

            configuration.Property("CRUserId")
                .HasComment("建立人員");

            #endregion
        }
    }
}
