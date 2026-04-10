using Workflow.Domain.Model;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Workflow.Infrastructure.EntityConfigurations
{
    class TakeNoEntityTypeConfiguration
        : IEntityTypeConfiguration<TakeNo>
    {
        public void Configure(EntityTypeBuilder<TakeNo> configuration)
        {
            configuration.ToTable("TakeNo");

            configuration.HasKey(x => x.Id);

            configuration.Property(x => x.Id)
                .ValueGeneratedOnAdd();

            configuration.Property(x => x.No)
                .HasComment("編號")
                .IsUnicode(true)
                .HasMaxLength(12);

            configuration.Property(x => x.Type)
                .HasComment("取號類型")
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

            #region Index

            configuration.HasIndex("CRUserId", "MDUserId");

            #endregion

            #region Description

            configuration.HasComment("取號表");

            configuration.Property(x => x.Id)
               .HasComment("索引");

            configuration.Property(x => x.No)
               .HasComment("編號");

            configuration.Property(x => x.Type)
               .HasComment("取號類型");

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
