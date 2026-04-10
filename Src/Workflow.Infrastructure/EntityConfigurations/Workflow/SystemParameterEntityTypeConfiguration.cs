using Workflow.Domain.Model;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Workflow.Infrastructure.EntityConfigurations
{
    class SystemParameterEntityTypeConfiguration
        : IEntityTypeConfiguration<SystemParameter>
    {
        public void Configure(EntityTypeBuilder<SystemParameter> configuration)
        {
            configuration.ToTable("SystemParameter");

            configuration.HasKey(x => x.Id);

            configuration.Property(x => x.Id)
                .ValueGeneratedNever();

            configuration.Property(x => x.Type)
                .IsUnicode(true)
                .HasMaxLength(50);

            configuration.Property(x => x.Value)
                .IsUnicode(true)
                .HasMaxLength(50);

            configuration.Property(x => x.Text)
                .IsUnicode(true)
                .HasMaxLength(50);

            configuration.HasOne(x => x.CRUser)
                .WithMany()
                .HasForeignKey("CRUserId")
                .OnDelete(DeleteBehavior.NoAction);

            configuration.HasOne(x => x.MDUser)
                .WithMany()
                .HasForeignKey("MDUserId")
                .OnDelete(DeleteBehavior.NoAction);

            #region Index

            configuration.HasIndex("CRUserId", "MDUserId");

            #endregion

            #region Description

            configuration.HasComment("系統參數");

            configuration.Property(x => x.Id)
               .HasComment("索引");

            configuration.Property(x => x.Type)
               .HasComment("參數類型");

            configuration.Property(x => x.Value)
               .HasComment("參數值");

            configuration.Property(x => x.ParentId)
               .HasComment("父索引");

            configuration.Property(x => x.Text)
               .HasComment("參數名稱");

            configuration.Property(x => x.CRDate)
                .HasComment("建立時間");

            configuration.Property(x => x.MDDate)
                .HasComment("編輯時間");

            configuration.Property(x => x.Status)
                .HasComment("狀態");

            configuration.Property("CRUserId")
                .HasComment("建立人員");

            configuration.Property("MDUserId")
                .HasComment("編輯人員");

            #endregion
        }
    }
}
