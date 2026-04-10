using Workflow.Domain.Model;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Workflow.Infrastructure.EntityConfigurations
{
    class CompanyEntityTypeConfiguration
        : IEntityTypeConfiguration<Company>
    {
        public void Configure(EntityTypeBuilder<Company> configuration)
        {
            configuration.ToTable("Company");

            configuration.HasKey(x => x.Id);

            configuration.Property(x => x.CmpName)
                .IsUnicode(true)
                .HasMaxLength(100);

            configuration.Property(x => x.CmpShort)
                .IsUnicode(true)
                .HasMaxLength(50);
        }
    }
}
