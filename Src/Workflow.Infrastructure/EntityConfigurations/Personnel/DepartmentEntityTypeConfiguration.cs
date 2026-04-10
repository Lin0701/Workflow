using Workflow.Domain.Model;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Workflow.Infrastructure.EntityConfigurations
{
    class DepartmentEntityTypeConfiguration
        : IEntityTypeConfiguration<Department>
    {
        public void Configure(EntityTypeBuilder<Department> configuration)
        {
            configuration.ToTable("Department");

            configuration.HasKey(x => x.Id);

            configuration.Property(x => x.DepartmentName)
                .IsUnicode(true)
                .HasMaxLength(20);

            configuration.Property(x => x.DepartmentCode)
                .IsUnicode(true)
                .HasMaxLength(10);

            configuration.Property(x => x.DepartmentNo)
                .IsUnicode(true)
                .HasMaxLength(5);

            configuration.HasOne(x => x.DepartmentParent)
                .WithMany()
                .HasForeignKey("DepartmentParentId")
                .OnDelete(DeleteBehavior.NoAction);

            configuration.HasOne(x => x.OrgUnit)
                .WithOne(x => x.Department)
                .HasForeignKey<OrgUnit>("DepartmentId");
        }
    }
}
