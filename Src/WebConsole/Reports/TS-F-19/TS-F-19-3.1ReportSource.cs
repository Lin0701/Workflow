using GrapeCity.ActiveReports;
using WebConsole.Extends;
using WebConsole.Infrastructure.Services.Workflow;

namespace WebConsole.Reports
{
    public class TS_F_19_31ReportSource : RDLReportSourceBase
    {

        private IWorkflowClient _client;

        public TS_F_19_31ReportSource(IWorkflowClient client)
        {
            _client = client;
        }

        protected override string GetReportName()
        {
            return "TS-F-19-3.1";
        }

        protected override async Task LocateDataSourceAsync(LocateDataSourceEventArgs args, CancellationToken cancellationToken)
        {
            var formInstanceId = args.Parameters.FirstOrDefault(x => x.Name == "FormInstanceId").Value.ToString();

            if (args.DataSet.Name == "GroupSort1")
            {
                var heads = await _client.GetFieldDataAsync(formInstanceId, 1);
                var list = heads.ToAnonymousObjList();
                args.Data = list;
            }

            if (args.DataSet.Name == "GroupSort2")
            {
                var bodys = await _client.GetTableDataAsync(formInstanceId, 2);

                var datas = bodys.Select(x => new
                {
                    Row = (long)x["Row"],
                    PNo = (string)x["PNo"],
                    Name = (string)x["Name"],
                    Unit = (string)x["Unit"],
                    Quantity = (string)x["Quantity"],
                    LoseReason = (string)x["LoseReason"],
                    UseYearLine = (string)x["UseYearLine"],
                    IsReplenish = (string)x["IsReplenish"],
                    SinglePrice = (string)x["SinglePrice"],
                    Percent = (string)x["Percent"] + "%",
                    TotalPrice = (string)x["TotalPrice"],
                }).ToList();

                args.Data = datas;
            }

            if (args.DataSet.Name == "ReviewHistory")
            {   
                var reviews = await _client.GetReviewHistoryDataAsync(formInstanceId);

                foreach (var item in reviews)
                {
                    var sign = Extends.SignatureExtensions.GenerateSignature(item["PositionName"].ToString(), item["DepartmentName"].ToString(), item["ApproverName"].ToString(), item["SignDate"].ToString());

                    item["Sign"] = sign;
                }

                var reviewList = reviews.ToAnonymousObjList();

                args.Data = reviewList;
            }
        }
    }
}
