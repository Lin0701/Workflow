using Workflow.Domain.Model;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Workflow.Infrastructure.EntityConfigurations
{
    class EmployeeCompanyEntityTypeConfiguration
        : IEntityTypeConfiguration<EmployeeCompany>
    {
        public void Configure(EntityTypeBuilder<EmployeeCompany> configuration)
        {
            configuration.ToTable("EmployeeCompany");

            configuration.HasKey(x => x.Id);

            configuration.HasOne(x => x.Employee)
                .WithMany(x => x.EmployeeCompanies)
                .HasForeignKey("EmployeeId")
                .OnDelete(DeleteBehavior.NoAction);

            configuration.HasOne(x => x.Company)
                .WithMany()
                .HasForeignKey("CompanyId")
                .OnDelete(DeleteBehavior.NoAction);

            //configuration.HasOne(x => x.Department)
            //    .WithMany()
            //    .HasForeignKey("DepartmentId")
            //    .OnDelete(DeleteBehavior.NoAction);

            configuration.HasOne(x => x.EmployeePosition)
                .WithMany()
                .HasForeignKey("EmployeePositionId")
                .OnDelete(DeleteBehavior.NoAction);
        }
    }
}
