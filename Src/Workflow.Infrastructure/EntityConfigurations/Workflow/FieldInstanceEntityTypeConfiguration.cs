using Workflow.Domain.Model;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Workflow.Infrastructure.EntityConfigurations
{
    class FieldInstanceEntityTypeConfiguration : IEntityTypeConfiguration<FieldInstance>
    {
        public void Configure(EntityTypeBuilder<FieldInstance> configuration)
        {
            configuration.ToTable("FieldInstance");
            configuration.HasKey(x => x.Id);

            configuration.Property(x => x.Id)
                .ValueGeneratedNever();

            configuration.Property(x => x.Label)
                .IsUnicode(true)
                .HasMaxLength(20);

            configuration.Property(x => x.Name)
                .IsUnicode(true)
                .HasMaxLength(50);

            configuration.Property(x => x.Value)
                .IsUnicode(true)
                .HasMaxLength(200);

            configuration.Property(x => x.FieldSettingJson)
                .IsUnicode(true);


            #region Index

            configuration.HasIndex("FormInstanceId");

            #endregion

            #region Description

            configuration.HasComment("欄位實例");

            configuration.Property(x => x.Id)
               .HasComment("索引");

            configuration.Property(x => x.Label)
                .HasComment("欄位標籤");

            configuration.Property(x => x.Name)
                .HasComment("欄位名稱");

            configuration.Property(x => x.Value)
                .HasComment("欄位值");

            configuration.Property("FormInstanceId")
                .HasComment("表單實例索引");

            #endregion

        }
    }
}
