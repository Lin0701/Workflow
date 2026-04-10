using Workflow.Domain.Model;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Workflow.Infrastructure.EntityConfigurations
{
    class UserEntityTypeConfiguration
        : IEntityTypeConfiguration<User>
    {
        public void Configure(EntityTypeBuilder<User> configuration)
        {
            configuration.ToTable("User");

            configuration.HasKey(x => x.Id);

            configuration.Property(x => x.Id)
                .HasComment("系統使用者")
                .ValueGeneratedNever();

            configuration.Property(x => x.Account)
                .HasComment("帳號")
                .IsUnicode(false)
                .HasMaxLength(30);

            configuration.Property(x => x.Name)
                .HasComment("姓名")
                .HasMaxLength(20);

            configuration.Property(x => x.Email)
                .HasComment("郵件地址")
                .HasMaxLength(254)
                .IsUnicode(false);


            configuration.HasOne(x => x.Employee)
                .WithMany()
                .HasForeignKey("EmployeeId")
                .OnDelete(DeleteBehavior.NoAction);

            configuration.Property("EmployeeId")
                .HasComment("公司員工索引");
        }
    }
}
