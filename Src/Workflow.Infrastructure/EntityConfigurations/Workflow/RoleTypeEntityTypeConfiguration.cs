using Workflow.Domain.Model;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Workflow.Infrastructure.EntityConfigurations
{
    class RoleTypeEntityTypeConfiguration
        : IEntityTypeConfiguration<RoleType>
    {
        public void Configure(EntityTypeBuilder<RoleType> configuration)
        {
            configuration.ToTable("RoleType");

            configuration.HasKey(x => x.Id);

            configuration.Property(x => x.Id)
                .ValueGeneratedNever();

            configuration.Property(x => x.RoleName)
                .IsUnicode(true)
                .HasMaxLength(20);

            #region Description

            configuration.HasComment("角色類別");

            configuration.Property(x => x.Id)
               .HasComment("索引");

            configuration.Property(x => x.RoleName)
               .HasComment("角色名稱");

            #endregion
        }
    }
}
