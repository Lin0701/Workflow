using Workflow.Domain.Model;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Workflow.Infrastructure.EntityConfigurations
{
    class EmployeePositionKindEntityTypeConfiguration
        : IEntityTypeConfiguration<EmployeePositionKind>
    {
        public void Configure(EntityTypeBuilder<EmployeePositionKind> configuration)
        {
            configuration.ToTable("EmployeePositionKind");

            configuration.HasKey(x => x.Id);

            configuration.Property(x => x.PositionKindName)
                .IsUnicode(true)
                .HasMaxLength(5);

            //configuration.HasOne(p => p.MDUser)
            //    .WithMany()
            //    .HasForeignKey("MDUserId")
            //    .OnDelete(DeleteBehavior.NoAction);

            //configuration.HasOne(p => p.CRUser)
            //    .WithMany()
            //    .HasForeignKey("CRUserId")
            //    .OnDelete(DeleteBehavior.NoAction);
        }
    }
}
