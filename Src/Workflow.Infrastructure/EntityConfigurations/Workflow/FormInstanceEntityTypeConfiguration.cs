using Workflow.Domain.Model;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Workflow.Infrastructure.EntityConfigurations
{
    class FormInstanceEntityTypeConfiguration : IEntityTypeConfiguration<FormInstance>
    {
        public void Configure(EntityTypeBuilder<FormInstance> configuration)
        {
            configuration.ToTable("FormInstance");
            configuration.HasKey(x => x.Id);

            configuration.Property(x => x.Id)
                .ValueGeneratedNever();

            configuration.Property(x => x.FormName)
                .IsUnicode(true)
                .HasMaxLength(50);

            configuration.Property(x => x.FormNo)
                .IsUnicode(true)
                .HasMaxLength(12);

            configuration.Property(x => x.Description)
                .IsUnicode(true)
                .HasMaxLength(200);

            configuration.Property(x => x.Version)
                .IsUnicode(true)
                .HasMaxLength(20);

            configuration.HasOne(x => x.CRUser)
                .WithMany()
                .HasForeignKey("CRUserId")
                .OnDelete(DeleteBehavior.NoAction);

            configuration.HasOne(x => x.MDUser)
                .WithMany()
                .HasForeignKey("MDUserId")
                .OnDelete(DeleteBehavior.NoAction);

            configuration.HasOne(x => x.Department)
                .WithMany()
                .HasForeignKey("DepartmentId")
                .OnDelete(DeleteBehavior.NoAction);

            configuration.HasOne(x => x.FormTemplate)
                .WithMany()
                .HasForeignKey("FormTemplateId")
                .OnDelete(DeleteBehavior.NoAction);

            configuration.HasMany(x => x.FieldInstances)
                .WithOne(x => x.FormInstance)
                .HasForeignKey("FormInstanceId");

            configuration.HasMany(x => x.WorkflowStageInstances)
                .WithOne(x => x.FormInstance)
                .HasForeignKey("FormInstanceId");

            configuration.HasMany(x => x.WorkflowStageHistorys)
                .WithOne(x => x.FormInstance)
                .HasForeignKey("FormInstanceId");

            #region Index

            configuration.HasIndex("CRUserId", "MDUserId", "DepartmentId");

            #endregion

            #region Description

            configuration.HasComment("表單實例");

            configuration.Property(x => x.Id)
               .HasComment("索引");

            configuration.Property(x => x.Version)
                .HasComment("版本編號");

            configuration.Property(x => x.FormName)
                .HasComment("表單名稱");

            configuration.Property(x => x.CRDate)
                .HasComment("建立時間");

            configuration.Property(x => x.MDDate)
                .HasComment("編輯時間");

            configuration.Property(x => x.StageOrder)
                .HasComment("目前流程關卡代碼");

            configuration.Property("CRUserId")
                .HasComment("建立人員索引");

            configuration.Property("MDUserId")
                .HasComment("編輯人員索引");

            #endregion

        }
    }
}
