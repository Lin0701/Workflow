using Workflow.Domain.Model;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Workflow.Infrastructure.EntityConfigurations
{
    class FieldTypeEntityTypeConfiguration
        : IEntityTypeConfiguration<FieldType>
    {
        public void Configure(EntityTypeBuilder<FieldType> configuration)
        {
            configuration.ToTable("FieldType");

            configuration.HasKey(x => x.Id);

            configuration.Property(x => x.Id)
                .HasComment("索引")
                .ValueGeneratedNever();

            configuration.Property(x => x.Name)
                .IsUnicode(true)
                .IsRequired()
                .HasMaxLength(100);

            configuration.Property(x => x.ComponentName)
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

            configuration.HasComment("欄位類別");

            configuration.Property(x => x.Id)
               .HasComment("索引");

            configuration.Property(x => x.ParentId)
                .HasComment("父索引");

            configuration.Property(x => x.Name)
                .HasComment("欄位類型名稱");

            configuration.Property(x => x.ComponentName)
                .HasComment("欄位元件名稱");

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
