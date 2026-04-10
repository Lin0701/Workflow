using GrapeCity.ActiveReports;
using GrapeCity.ActiveReports.ReportsCore.Tools;
using GrapeCity.Enterprise.Data.Expressions.Evaluation;
using GrapeCity.Viewer.Common.Model;
using WebConsole.Extends;
using WebConsole.Infrastructure.Services.Workflow;

namespace WebConsole.Reports
{
    public class TS_F_11_42ReportSource : RDLReportSourceBase
    {

        private IWorkflowClient _client;

        public TS_F_11_42ReportSource(IWorkflowClient client)
        {
            _client = client;
        }

        protected override string GetReportName()
        {
            return "TS-F-11-4.2";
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
                    Quantity = (string)x["Quantity"],
                    Unit = (string)x["Unit"],
                    SendDate = DateTime.TryParse((string)x["SendDate"],out DateTime sendDate) == true ? sendDate.GetShortDateTime() : "",
                    UsefulDate = (string)x["UsefulYearLine"],
                    AccNo = (string)x["AccNo"],
                    TotalPrice = (string)x["TotalPrice"],
                    Depreciation = (string)x["Depreciation"],
                    ResidualPrice = (string)x["ResidualPrice"],
                    Reason = (string)x["MoveReason"],
                    BuyNo = (string)x["BuyNo"],
                }).ToList();

                args.Data = datas;
            }

            if (args.DataSet.Name == "ReviewHistory")
            {
                var reviews = await _client.GetReviewHistoryDataAsync(formInstanceId);

                foreach (var item in reviews)
                {
                    var sign = SignatureExtensions.GenerateSignature(item["PositionName"].ToString(), item["DepartmentName"].ToString(), item["ApproverName"].ToString(), item["SignDate"].ToString());
                    item["Sign"] = sign;
                }

                var reviewList = reviews.ToAnonymousObjList();

                args.Data = reviewList;
            }
        }
    }
}
