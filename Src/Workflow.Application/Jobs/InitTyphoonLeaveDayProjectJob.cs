//using IdGen;
//using Leave.Application.BackgroundServices;
//using Leave.Domain.Model;
//using Microsoft.EntityFrameworkCore;
//using Microsoft.Extensions.Logging;

//namespace Leave.Application.Jobs
//{
//    class InitTyphoonLeaveDayProjectJob : ITaskJob
//    {
//        private ILogger<InitTyphoonLeaveDayProjectJob> _log;
//        private ILeaveContext _context;
//        private IdGenerator _idGenerator;

//        public InitTyphoonLeaveDayProjectJob(
//            ILogger<InitTyphoonLeaveDayProjectJob> log,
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

//            var project = this._context.Set<TyphoonLeaveDayProject>().Find((long)executionContext.Data["projectId"])!;
//            var crUser = this._context.Set<User>().Find((int)executionContext.Data["crUserId"])!;

//            this._log.LogInformation($"給假專案:{project.Name}開始初始化....");

//            //不需簽到的員工
//            var notNeedSignEmployees = this._context.Set<PaySet>().Where(x => x.Sign == false && x.ULast == 1).Select(x => x.Employee).ToList();

//            //以班表資料取得颱風期間有上班的人員
//            //條件:WSType > 3 且 < 999 (排除特定班別)
//            var typhoonStartDate = project.TyphoonStartTime.Date.AddDays(-1); //跨天處理
//            var typhoonEndDate = project.TyphoonEndTime.Date;
//            var details = this._context.Set<LeaveDayProjectDetail>()
//                .Include(x => x.Employee)
//                .Where(x => x.Project == project)
//                .ToList();
//            var wsItems = this._context.Set<WSItem>()
//                .Include(x => x.Employee)
//                .Include(x => x.WSType)
//                .Where(x => x.WSItemDate >= typhoonStartDate && x.WSItemDate <= typhoonEndDate && x.WSType.Id > 3 && x.WSType.Id < 999);

//            foreach (var item in wsItems)
//            {
//                this._log.LogInformation($"員工:{item.Employee.Cname},日期:{item.WSItemDate.ToString("yyyy-MM-dd")}");

//                //上班時間計算
//                var workStartTime = default(DateTime);
//                var workEndTime = default(DateTime);
//                if (notNeedSignEmployees.Contains(item.Employee))
//                {
//                    //不需打卡人員以班別作為上班時間
//                    workStartTime = item.WSItemDate.AddMinutes(item.WSType.StarHour * 60 + item.WSType.StarMinute);
//                    workEndTime = workStartTime.AddHours(8);

//                    this._log.LogInformation($"不需打卡");
//                }
//                else
//                {
//                    //無打卡資料則代表沒上班
//                    if (item.StarCardDateTime1 != null && item.EndCardDateTime1 != null)
//                    {
//                        this._log.LogInformation($"打卡時間:{item.StarCardDateTime1.Value.ToString("yyyy-MM-dd HH:mm")}~{item.EndCardDateTime1.Value.ToString("yyyy-MM-dd HH:mm")}");

//                        workStartTime = item.WSItemDate.AddMinutes(item.WSType.StarHour * 60 + item.WSType.StarMinute);
//                        workEndTime = workStartTime.AddHours(8);

//                        //打卡時間大於班表時間表示遲到 以打卡時間為準
//                        if(item.StarCardDateTime1 > workStartTime)
//                        {
//                            workStartTime = item.StarCardDateTime1.Value;
//                        }

//                        //打卡時間小於班表時間表示早退 以打卡時間為準
//                        if (item.EndCardDateTime1 < workEndTime)
//                        {
//                            workEndTime = item.EndCardDateTime1.Value;
//                        }
//                    }
//                    else
//                    {
//                        this._log.LogInformation($"無打卡資料");
//                        continue;
//                    }
//                }
//                this._log.LogInformation($"上班時間:{workStartTime.ToString("yyyy-MM-dd HH:mm")}~{workEndTime.ToString("yyyy-MM-dd HH:mm")}");


//                if (workStartTime < project.TyphoonEndTime && workEndTime > project.TyphoonStartTime)
//                {
//                    //符合颱風期間上班時間計算
//                    if (workStartTime < project.TyphoonStartTime)
//                    {
//                        workStartTime = project.TyphoonStartTime;
//                    }

//                    if (workEndTime > project.TyphoonEndTime)
//                    {
//                        workEndTime = project.TyphoonEndTime;
//                    }

//                    //給假時數計算 0-2為2小時 2-4為4小時 4-8為8小時 
//                    var workMinutes = (int)(workEndTime - workStartTime).TotalMinutes;
//                    if (workMinutes <= 120)
//                    {
//                        workMinutes = 120;
//                    }
//                    else if (workMinutes > 120 && workMinutes <= 240)
//                    {
//                        workMinutes = 240;
//                    }
//                    else
//                    {
//                        workMinutes = 480;
//                    }

//                    this._log.LogInformation($"符合颱風發布期間共需給假{workMinutes}分鐘");

//                    var detail = details.FirstOrDefault(x => x.Employee == item.Employee);
//                    if (detail is null)
//                    {
//                        this._log.LogInformation($"新增明細");

//                        var id = this._idGenerator.CreateId();
//                        detail = new LeaveDayProjectDetail(id, project, item.Employee, workMinutes, crUser);
//                        details.Add(detail);
//                        this._context.Add(detail);
//                    }
//                    else
//                    {
//                        var totalMinutes = detail.TotalMinutes + workMinutes;
//                        this._log.LogInformation($"更新明細,給假更新後時數:{totalMinutes}分鐘");

//                        detail.Update(totalMinutes, crUser);
//                    }
//                }
//                else
//                {
//                    this._log.LogInformation($"不符合颱風發布期間");
//                }
//            }

//            await this._context.SaveEntitiesAsync(cancellationToken);

//            this._log.LogInformation($"給假專案:{project.Name}初始化完成....");
//        }
//    }
//}
