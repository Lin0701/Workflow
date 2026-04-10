using GrapeCity.ActiveReports;
using WebConsole.Extends;
using WebConsole.Infrastructure.Services.Workflow;

namespace WebConsole.Reports
{
    public class TS_F_18_41ReportSource : RDLReportSourceBase
    {

        private IWorkflowClient _client;

        public TS_F_18_41ReportSource(IWorkflowClient client)
        {
            _client = client;
        }

        protected override string GetReportName()
        {
            return "TS-F-18-4.1";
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
                    Spec = (string)x["Spec"],
                    SendQuantity = (string)x["SendQuantity"],
                    Unit = (string)x["Unit"],
                    ApplyQuantity = (string)x["ApplyQuantity"],
                    SinglePrice = (string)x["SinglePrice"],
                    TotalPrice = (string)x["TotalPrice"],
                    Remark = (string)x["Remark"]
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
