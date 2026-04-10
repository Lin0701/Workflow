using Workflow.Domain.Model;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Workflow.Infrastructure.EntityConfigurations
{
    class AgentSettingEntityTypeConfiguration
        : IEntityTypeConfiguration<AgentSetting>
    {
        public void Configure(EntityTypeBuilder<AgentSetting> configuration)
        {
            configuration.ToTable("AgentSetting");

            configuration.HasComment("代理人設定");

            configuration.HasKey(x => x.Id);

            configuration.Property(x => x.Id)
                .HasComment("索引")
                .ValueGeneratedNever();

            configuration.Property(x => x.Reason)
                .IsUnicode(true)
                .HasMaxLength(150);

            configuration.Property(x => x.FormTemplateIdsJson)
                .IsUnicode(true);

            configuration.HasOne(x => x.Approver)
                .WithMany()
                .HasForeignKey("ApproverId")
                .OnDelete(DeleteBehavior.NoAction);

            configuration.HasOne(x => x.Agent)
                .WithMany()
                .HasForeignKey("AgentId")
                .OnDelete(DeleteBehavior.NoAction);

            configuration.HasOne(x => x.CRUser)
                .WithMany()
                .HasForeignKey("CRUserId")
                .OnDelete(DeleteBehavior.NoAction);

            configuration.HasOne(x => x.MDUser)
                .WithMany()
                .HasForeignKey("MDUserId")
                .OnDelete(DeleteBehavior.NoAction);

            #region Index

            configuration.HasIndex("AgentId", "CRUserId", "ApproverId", "MDUserId");

            #endregion

            #region Description

            configuration.HasComment("代理人設定");

            configuration.Property("ApproverId")
                .HasComment("審核人");

            configuration.Property("AgentId")
                .HasComment("代理人");

            configuration.Property("CRUserId")
                .HasComment("建立人");

            configuration.Property("MDUserId")
                .HasComment("編輯人員");

            configuration.Property(x => x.CRDate)
                .HasComment("建立日期");

            configuration.Property(x => x.MDDate)
                .HasComment("編輯日期");

            configuration.Property(x => x.Reason)
                .HasComment("代理原因");

            configuration.Property(x => x.FormTemplateIdsJson)
                .HasComment("可簽核表單");

            configuration.Property(x => x.Status)
                .HasComment("狀態");

            #endregion
        }
    }
}
