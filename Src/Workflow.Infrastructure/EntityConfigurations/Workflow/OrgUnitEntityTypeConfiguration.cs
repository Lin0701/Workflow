using Workflow.Domain.Model;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Workflow.Infrastructure.EntityConfigurations
{
    class OrgUnitEntityTypeConfiguration
        : IEntityTypeConfiguration<OrgUnit>
    {
        public void Configure(EntityTypeBuilder<OrgUnit> configuration)
        {
            configuration.ToTable("OrgUnit");
            configuration.HasKey(x => x.Id);

            configuration.Property(x => x.Id)
                .ValueGeneratedOnAdd();

            #region Description

            configuration.HasComment("公司單位關聯表");

            configuration.Property(x => x.Id)
               .HasComment("索引");

            configuration.Property(x => x.DepartmentParentId)
               .HasComment("父索引");

            configuration.Property(x => x.Icon)
                .IsUnicode(true)
                .HasMaxLength(50);

            configuration.Property(x => x.Color)
                .IsUnicode(true)
                .HasMaxLength(50);

            #endregion

        }
    }
}
