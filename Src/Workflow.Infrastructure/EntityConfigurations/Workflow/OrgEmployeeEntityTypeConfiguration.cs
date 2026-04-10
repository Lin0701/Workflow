//using Workflow.Domain.Model;
//using Microsoft.EntityFrameworkCore;
//using Microsoft.EntityFrameworkCore.Metadata.Builders;
//using Workflow.Domain.Model.Workflow;

//namespace Workflow.Infrastructure.EntityConfigurations
//{
//    class OrgEmployeeEntityTypeConfiguration
//        : IEntityTypeConfiguration<OrgEmployee>
//    {
//        public void Configure(EntityTypeBuilder<OrgEmployee> configuration)
//        {
//            configuration.ToTable("OrgEmployee");

//            configuration.HasKey(x => x.Id);

//            configuration.Property(x => x.Id)
//               .ValueGeneratedOnAdd();

//            configuration.HasOne(x => x.Employee)
//                .WithMany()
//                .HasForeignKey("EmployeeId")
//                .OnDelete(DeleteBehavior.NoAction);

//            configuration.HasMany(x => x.OrgRoleTypes)
//                .WithMany(x => x.OrgEmployees)
//                .UsingEntity<Dictionary<string,object>>(
//                    "OrgEmployeeRole",
//                    x => x.HasOne<OrgRoleType>().WithMany().HasForeignKey("OrgRoleTypeId").OnDelete(DeleteBehavior.NoAction),
//                    x => x.HasOne<OrgEmployee>().WithMany().HasForeignKey("OrgEmployeeId").OnDelete(DeleteBehavior.NoAction),
//                    x =>
//                    {
//                        x.HasKey("OrgRoleTypeId", "OrgEmployeeId");
//                        x.ToTable("OrgEmployeeRole");
//                        x.HasIndex("OrgRoleTypeId", "OrgEmployeeId");
//                    }
//                );

//            #region Description

//            configuration.HasComment("公司員工關聯表");

//            configuration.Property(x => x.Id)
//               .HasComment("索引");

//            #endregion

//        }
//    }
//}
