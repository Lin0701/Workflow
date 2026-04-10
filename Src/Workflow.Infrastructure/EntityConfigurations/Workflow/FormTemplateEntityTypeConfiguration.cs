using Workflow.Domain.Model;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Workflow.Infrastructure.EntityConfigurations
{
    class FormTemplateEntityTypeConfiguration
        : IEntityTypeConfiguration<FormTemplate>
    {
        public void Configure(EntityTypeBuilder<FormTemplate> configuration)
        {
            configuration.ToTable("FormTemplate");
            configuration.HasKey(x => x.Id);

            configuration.Property(x => x.Id)
                .ValueGeneratedNever();

            configuration.Property(x => x.FormTemplateName)
                .IsUnicode(true)
                .HasMaxLength(50);

            configuration.Property(x => x.Description)
                .IsUnicode(true)
                .HasMaxLength(200);

            configuration.Property(x => x.Version)
                .IsUnicode(true)
                .HasMaxLength(20);

            configuration.Property(x => x.FieldJson)
                .IsUnicode(true);

            configuration.Property(x => x.WorkflowJson)
                .IsUnicode(true);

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

            #region Index

            configuration.HasIndex("CRUserId", "MDUserId", "DepartmentId");

            #endregion

            #region Description

            configuration.HasComment("表單模板");

            configuration.Property(x => x.Id)
               .HasComment("索引");

            configuration.Property(x => x.FormTemplateName)
                .HasComment("表單模板名稱");

            configuration.Property(x => x.Version)
                .HasComment("版本編號");

            configuration.Property(x => x.Description)
                .HasComment("描述");

            configuration.Property(x => x.CRDate)
                .HasComment("建立時間");

            configuration.Property(x => x.MDDate)
                .HasComment("編輯時間");

            configuration.Property(x => x.Status)
                .HasComment("狀態");

            configuration.Property("DepartmentId")
                .HasComment("單位部門索引");

            configuration.Property("CRUserId")
                .HasComment("建立人員索引");

            configuration.Property("MDUserId")
                .HasComment("編輯人員索引");

            #endregion

        }
    }
}
