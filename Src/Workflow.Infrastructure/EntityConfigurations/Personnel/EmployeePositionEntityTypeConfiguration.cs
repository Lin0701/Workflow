using Workflow.Domain.Model;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Workflow.Infrastructure.EntityConfigurations
{
    class EmployeePositionEntityTypeConfiguration
        : IEntityTypeConfiguration<EmployeePosition>
    {
        public void Configure(EntityTypeBuilder<EmployeePosition> configuration)
        {
            configuration.ToTable("EmployeePosition");

            configuration.HasKey(x => x.Id);

            configuration.Property(x => x.PositionName)
                .IsUnicode(true)
                .HasMaxLength(50);

            configuration.Property(x => x.Code)
                .IsUnicode(true)
                .HasMaxLength(10);
        }
    }
}
