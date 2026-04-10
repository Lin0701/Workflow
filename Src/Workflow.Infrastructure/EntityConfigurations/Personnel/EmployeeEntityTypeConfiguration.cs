using Workflow.Domain.Model;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Workflow.Infrastructure.EntityConfigurations
{
    class EmployeeEntityTypeConfiguration
        : IEntityTypeConfiguration<Employee>
    {
        public void Configure(EntityTypeBuilder<Employee> configuration)
        {
            configuration.ToTable("Employee");

            configuration.HasKey(x => x.Id);

            configuration.Property(x => x.Cname)
                .IsUnicode(true)
                .HasMaxLength(20);

            configuration.Property(x => x.EmployeeNo)
                .IsUnicode(true)
                .HasMaxLength(11);

            configuration.Property(x => x.CardCode)
                .IsUnicode(true)
                .HasMaxLength(10);

            configuration.Property(x => x.IDNumber)
                .IsUnicode(true)
                .HasMaxLength(10);

            configuration.Property(x => x.Email)
                .HasMaxLength(254)
                .IsUnicode(false)
                .IsRequired();

            configuration
                .HasMany(x => x.RoleTypes)
                .WithMany(x => x.Employees)
                .UsingEntity<EmployeeRole>(
                    x => x.HasOne(y => y.RoleType)
                        .WithMany(y => y.EmployeeRoles)
                        .HasForeignKey("RoleTypeId")
                        .OnDelete(DeleteBehavior.NoAction),

                    x => x.HasOne(y => y.Employee)
                        .WithMany(y => y.EmployeeRoles)
                        .HasForeignKey("EmployeeId")
                        .OnDelete(DeleteBehavior.NoAction),

                    x =>
                    {
                        x.ToTable("EmployeeRole");
                        x.HasKey("RoleTypeId", "EmployeeId");
                        x.HasIndex("RoleTypeId", "EmployeeId");
                    }
                );

            configuration.HasMany(x => x.Agent)
                .WithMany(x => x.Reviewer)
                .UsingEntity<Dictionary<string, object>>(
                    "EmployeeAgent",
                    x => x.HasOne<Employee>().WithMany().HasForeignKey("ReviewerId").OnDelete(DeleteBehavior.NoAction),
                    x => x.HasOne<Employee>().WithMany().HasForeignKey("AgentId").OnDelete(DeleteBehavior.NoAction),
                    x =>
                    {
                        x.HasKey("ReviewerId", "AgentId");
                        x.ToTable("EmployeeAgent");
                        x.HasIndex("ReviewerId", "AgentId");
                    }
                );
        }
    }
}
