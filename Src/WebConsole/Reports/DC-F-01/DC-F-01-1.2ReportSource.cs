using GrapeCity.ActiveReports;
using WebConsole.Infrastructure.Services.Workflow;

namespace WebConsole.Reports
{
    public class DC_F_01_12ReportSource : RDLReportSourceBase
    {

        private IWorkflowClient _client;

        public DC_F_01_12ReportSource(IWorkflowClient client)
        {
            _client = client;
        }

        protected override string GetReportName()
        {
            return "DC-F-01-1.2";
        }

        protected override async Task LocateDataSourceAsync(LocateDataSourceEventArgs args, CancellationToken cancellationToken)
        {
            var formId = args.Parameters.FirstOrDefault(x => x.Name == "FormId").Value.ToString();

            //if (args.DataSet.Name == "Head")
            //{
            //    var heads = await _client.GetHeadAsync(formId);
            //    var list = heads.ToAnonymousObjList();
            //    args.Data = list;
            //}

            //if (args.DataSet.Name == "Body")
            //{
            //    var bodys = await _client.GetBodyAsync(formId);

            //    var list = bodys.ToAnonymousObjList();

            //    args.Data = list;
            //}

            //if (args.DataSet.Name == "Review")
            //{
            //    var reviews = await _client.GetReviewAsync(formId);

            //    foreach (var item in reviews)
            //    {
            //        var sign = Extends.SignatureExtensions.GenerateSignature(item["Unit"].ToString(), item["Title"].ToString(), item["SignName"].ToString(), item["SignDate"].ToString());

            //        item["Sign"] = sign;
            //    }

            //    var reviewList = reviews.ToAnonymousObjList();

            //    args.Data = reviewList;
            //}
        }
    }
}
