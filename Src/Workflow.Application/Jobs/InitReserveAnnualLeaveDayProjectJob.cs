//using IdGen;
//using Workflow.Application.BackgroundServices;
//using Workflow.Domain.Model;
//using Microsoft.EntityFrameworkCore;
//using Microsoft.Extensions.Logging;
//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;
//using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;

//namespace Workflow.Application.Jobs
//{
//    class InitReserveAnnualLeaveDayProjectJob : ITaskJob
//    {
//        private ILogger<InitReserveAnnualLeaveDayProjectJob> _log;
//        private ILeaveContext _context;
//        private IdGenerator _idGenerator;

//        public InitReserveAnnualLeaveDayProjectJob(
//            ILogger<InitReserveAnnualLeaveDayProjectJob> log,
//            ILeaveContext context,
//            IdGenerator idGenerator
//            )
//        {
//            this._log = log;
//            this._context = context;
//            this._idGenerator = idGenerator;
//        }

//        public async ValueTask ExecuteAsync(JobExecutionContext executionContext, CancellationToken cancellationToken = default)
//        {
//            await Task.Delay(3000);

//            var project = this._context.Set<ReserveAnnualLeaveDayProject>().Find((long)executionContext.Data["projectId"])!;
//            var crUser = this._context.Set<User>().Find((int)executionContext.Data["crUserId"])!;

//            this._log.LogInformation($"給假專案:{project.Name}開始初始化....");

//            var startDate = new DateTime(project.Year, 1, 1);
//            var endDate = startDate.AddYears(1).AddDays(-1);
//            var leaveDays = this._context.Set<LeaveDay>()
//                .Include(x => x.Employee)
//                .ThenInclude(x => x.EmployeeCompanies)
//                .Where(x => x.StartDate >= startDate && x.StartDate <= endDate && x.LeaveType.Id == LeaveType.S && x.TotalMinutes - x.UseMinutes > 0 && x.Employee.EmployeeCompanies.Any(c => c.Active == 1 && c.StatusId == 2));

//            var details = this._context.Set<LeaveDayProjectDetail>().Where(x => x.Project == project).ToList();
//            foreach (var leaveDay in leaveDays)
//            {
//                this._log.LogInformation($"員工:{leaveDay.Employee.Cname},特別假時數:{leaveDay.TotalMinutes}分鐘,已使用時數{leaveDay.UseMinutes}分鐘");

//                var detail = details.FirstOrDefault(x => x.Employee == leaveDay.Employee);
//                if (detail is null)
//                {
//                    var id = this._idGenerator.CreateId();
//                    detail = new LeaveDayProjectDetail(id, project, leaveDay.Employee, leaveDay.TotalMinutes - leaveDay.UseMinutes, crUser);
//                    this._context.Add(detail);
//                }
//                else
//                {
//                    detail.Update(leaveDay.TotalMinutes - leaveDay.UseMinutes, crUser);
//                }
//            }

//            await this._context.SaveEntitiesAsync(cancellationToken);

//            this._log.LogInformation($"給假專案:{project.Name}初始化完成....");
//        }
//    }
//}
