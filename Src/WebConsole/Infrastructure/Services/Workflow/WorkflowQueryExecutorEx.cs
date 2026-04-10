using GrapeCity.ActiveReports.Expressions.Remote.GlobalDataTypes;
using GraphQL.EntityFramework.Client;
using NPOI.POIFS.Properties;
using NPOI.SS.Formula.Functions;
using WebConsole.Infrastructure.Codes;
using WebConsole.Models;

namespace WebConsole.Infrastructure.Services.Workflow
{
    #region Data

    public class EmployeeData
    {
        public string CompanyId { get; set; } = null!;
        public string EmployeeId { get; set; } = null!;
        public string EmployeeNo { get; set; } = null!;
        public string DepartmentId { get; set; } = null!;
        public string DepartmentNo { get; set; } = null!;
        public string DepartmentCode { get; set; } = null!;
        public string DepartmentName { get; set; } = null!;
        public string CmpShort { get; set; } = null!;
        public string CName { get; set; } = null!;
        public string CardCode { get; set; } = null!;
        public string EmployeePositionKindId { get; set; } = null!;
    }

    public class DepartmentData
    {
        public string Id { get; set; } = null!;
        public string DepartmentCode { get; set; } = null!;
        public string DepartmentNo { get; set; } = null!;
        public string DepartmentName { get; set; } = null!;
    }

    public class EmployeeRankData
    {
        public string Id { get; set; } = null!;
        public string RankName { get; set; } = null!;
    }

    public class SystemParameterData
    {
        public const string AndOr = "1";
        public const string ReviewFilter = "4";
        public const string ReviewType = "17";
        public const string UploadType = "21";
        public const string Website = "27";

        public string Id { get; set; } = null!;

        public string Type { get; set; } = null!;

        public string? Value { get; set; }

        public string? ParentId { get; set; }

        public string Text { get; set; } = null!;

        public int Status { get; set; }
    }

    public class FieldTypeData
    {
        public string Id { get; set; } = null!;
        public string? ParentId { get; set; }
        public string Name { get; set; } = null!;
        public string ComponentName { get; set; } = null!;
        public string Icon { get; set; } = null!;
        public int Status { get; set; }
    }

    #endregion

    public partial interface IWorkflowQueryExecutor
    {        
        //Employee
        Task<EmployeeData> GetEmployeeById(string id);
        Task<EmployeeData?> GetEmployeeByEmployeeID(string employeeID);
        Task<EmployeeData?> GetEmployeeByCardCode(string cardCode);

        //Department
        Task<DepartmentData?> GetDepartmentByDepartmentNo(string departmentNo);

        Task<DepartmentData> GetDepartmentByEmployeeId(string employeeId);

        Task<List<SystemParameterData>> GetParameterData(string id);
        Task<List<FieldTypeData>> GetFieldTypeData();
    }
    
    public partial class WorkflowQueryExecutor
    {
        #region Employee

        public async Task<EmployeeData> GetEmployeeById(string id)
        {
            var criteria = CriteriaFactory.Create(new
            {
                id = default(string)!,
                active = default(int),
                company = new
                {
                    id = default(string)!,
                    cmpShort = default(string)!
                },
                employee = new
                {
                    id = default(string)!,
                    employeeNo = default(string)!,
                    cname = default(string)!,
                    cardCode = default(string)!
                },
                department = new
                {
                    id = default(string)!,
                    departmentNo = default(string)!,
                    departmentCode = default(string)!,
                    departmentName = default(string)!
                },
                employeePosition = new
                {
                    employeePositionKind = new
                    {
                        id = default(string)!
                    }
                }
            });

            criteria.AddFilter(x => x.active == 1 && x.employee.id == id);

            var result = await this.RunQueryAsync(criteria, "employeeCompanys");


            var data = result.Data.First();
            var emp = new EmployeeData
            {
                CompanyId = data.company.id,
                CmpShort = data.company.cmpShort,
                EmployeeId = data.employee.id,
                EmployeeNo = data.employee.employeeNo,
                CName = data.employee.cname,
                CardCode = data.employee.cardCode,
                DepartmentId = data.department.id,
                DepartmentCode = data.department.departmentCode,
                DepartmentNo = data.department.departmentNo,
                DepartmentName = data.department.departmentName,
                EmployeePositionKindId = data.employeePosition.employeePositionKind.id
            };

            return emp;
        }

        public async Task<EmployeeData?> GetEmployeeByEmployeeID(string employeeID)
        {
            var criteria = CriteriaFactory.Create(new
            {
                id = default(string)!,
                active = default(int),
                company = new
                {
                    id = default(string)!,
                    cmpShort = default(string)!
                },
                employee = new
                {
                    id = default(string)!,
                    employeeNo = default(string)!,
                    cname = default(string)!,
                    cardCode = default(string)!
                },
                department = new
                {
                    id = default(string)!,
                    departmentNo = default(string)!,
                    departmentCode = default(string)!,
                    departmentName = default(string)!
                },
                employeePosition = new
                {
                    employeePositionKind = new
                    {
                        id = default(string)!
                    }
                }
            });

            criteria.AddFilter(x => x.active == 1 && x.employee.employeeNo == employeeID);

            var result = await this.RunQueryAsync(criteria, "employeeCompanys");

            var emp = default(EmployeeData?);
            if (result.Data.Count != 0)
            {
                var data = result.Data.First();
                emp = new EmployeeData
                {
                    CompanyId = data.company.id,
                    CmpShort = data.company.cmpShort,
                    EmployeeId = data.employee.id,
                    EmployeeNo = data.employee.employeeNo,
                    CName = data.employee.cname,
                    CardCode = data.employee.cardCode,
                    DepartmentId = data.department.id,
                    DepartmentCode = data.department.departmentCode,
                    DepartmentNo = data.department.departmentNo,
                    DepartmentName = data.department.departmentName,
                    EmployeePositionKindId = data.employeePosition.employeePositionKind.id
                };
            }

            return emp;
        }

        public async Task<EmployeeData?> GetEmployeeByCardCode(string cardCode)
        {
            var criteria = CriteriaFactory.Create(new
            {
                id = default(string)!,
                active = default(int),
                company = new
                {
                    id = default(string)!,
                    cmpShort = default(string)!
                },
                employee = new
                {
                    id = default(string)!,
                    employeeNo = default(string)!,
                    cname = default(string)!,
                    cardCode = default(string)!
                },
                department = new
                {
                    id = default(string)!,
                    departmentNo = default(string)!,
                    departmentCode = default(string)!,
                    departmentName = default(string)!
                },
                employeePosition = new
                {
                    employeePositionKind = new
                    {
                        id = default(string)!
                    }
                }
            });

            criteria.AddFilter(x => x.active == 1 && x.employee.cardCode != "" && x.employee.cardCode == cardCode);

            var result = await this.RunQueryAsync(criteria, "employeeCompanys");

            var emp = default(EmployeeData?);
            if (result.Data.Count != 0)
            {
                var data = result.Data.First();
                emp = new EmployeeData
                {
                    CompanyId = data.company.id,
                    CmpShort = data.company.cmpShort,
                    EmployeeId = data.employee.id,
                    EmployeeNo = data.employee.employeeNo,
                    CName = data.employee.cname,
                    CardCode = data.employee.cardCode,
                    DepartmentId = data.department.id,
                    DepartmentCode = data.department.departmentCode,
                    DepartmentNo = data.department.departmentNo,
                    DepartmentName = data.department.departmentName,
                    EmployeePositionKindId = data.employeePosition.employeePositionKind.id
                };
            }

            return emp;
        }

        #endregion

        #region Department
        public async Task<DepartmentData?> GetDepartmentByDepartmentNo(string departmentNo)
        {
            var criteria = CriteriaFactory.Create(new
            {
                id = default(string)!,
                departmentCode = default(string)!,
                departmentNo = default(string)!,
                departmentName = default(string)!
            });

            criteria.AddFilter(x => x.departmentNo == departmentNo);

            var result = await this.RunQueryAsync(criteria, "departments");

            var emp = default(DepartmentData?);
            if (result.Data.Count != 0)
            {
                var data = result.Data.First();
                emp = new DepartmentData
                {
                    Id = data.id,
                    DepartmentCode = data.departmentCode,
                    DepartmentNo = data.departmentNo,
                    DepartmentName = data.departmentName
                };
            }

            return emp;
        }

        public async Task<DepartmentData> GetDepartmentByEmployeeId(string employeeId)
        {
            var criteria = CriteriaFactory.Create(new
            {
                id = default(string)!,
                active = default(int),
                statusId = default(int),
                employee = new
                {
                    id = default(string)!,
                    employeeNo = default(string)!,
                    cname = default(string)!,
                    cardCode = default(string)!
                },
                department = new
                {
                    id = default(string)!,
                    departmentNo = default(string)!,
                    departmentCode = default(string)!,
                    departmentName = default(string)!
                },
            });

            criteria.AddFilter(x =>  x.employee.id == employeeId && x.active == 1 && x.statusId == 2);

            var result = await this.RunQueryAsync(criteria, "employeeCompanys");

            var data = new DepartmentData();

            if (result.Data is not null)
            {
                var item = result.Data.First();

                data = new DepartmentData
                {
                    Id = item.department.id,
                    DepartmentCode = item.department.departmentCode,
                    DepartmentNo = item.department.departmentNo,
                    DepartmentName = item.department.departmentName
                };
            }

            return data;
        }


        #endregion

        #region Workflow

        public async Task<List<SystemParameterData>> GetParameterData(string id)
        {
            var criteria = CriteriaFactory.Create(new
            {
                id = default(string)!,
                type = default(string)!,
                value = default(string)!,
                parentId = default(string)!,
                text = default(string)!,
                status = default(int)!
            });

            criteria.AddFilter(x => x.status == StatusType.Enable);
            criteria.AddFilter(x => x.parentId == id);

            var result = await this.RunQueryAsync(criteria, "systemParameter");

            var datas = new List<SystemParameterData>();

            if (result.Data is not null)
            {
                datas = result.Data.Select(x => new SystemParameterData
                {
                    Id = x.id,
                    Type = x.type,
                    Value = x.value,
                    ParentId = x.parentId,
                    Text = x.text,
                    Status = x.status,
                }).ToList();
            }

            return datas;
        }

        public async Task<List<FieldTypeData>> GetFieldTypeData()
        {
            var criteria = CriteriaFactory.Create(new
            {
                id = default(string)!,
                parentId = default(string?),
                name = default(string)!,
                componentName = default(string)!,
                icon = default(string)!,
                status = default(int)!,
            });

            criteria.AddFilter(x => x.status == StatusType.Enable);

            var result = await this.RunQueryAsync(criteria, "fieldType");

            var datas = new List<FieldTypeData>();

            if (result.Data is not null)
            {
                datas = result.Data.Select(x => new FieldTypeData
                {
                    Id = x.id,
                    ParentId = x.parentId,
                    Name = x.name,
                    ComponentName = x.componentName,
                    Icon = x.icon,
                    Status = x.status
                }).ToList();
            }

            return datas;
        }

        #endregion
    }
}
