using Workflow.Domain.Model;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Workflow.Infrastructure.EntityConfigurations
{
    class DepartmentParentEntityTypeConfiguration
        : IEntityTypeConfiguration<DepartmentParent>
    {
        public void Configure(EntityTypeBuilder<DepartmentParent> configuration)
        {
            configuration.ToTable("DepartmentParent");

            configuration.HasKey(x => x.Id);

            configuration.Property(x => x.Name)
                .IsUnicode(true)
                .HasMaxLength(20);
        }
    }
}
