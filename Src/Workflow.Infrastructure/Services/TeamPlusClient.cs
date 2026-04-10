using System.Text;
using System.Text.Json;

namespace Workflow.Infrastructure.Services
{
    public class TeamPlusMessage
    {
        public int Channel { get; set; }
        public int EmployeeSerial { get; set; }
        public string Message { get; set; } = null!;
    }

    public class TeamPlusResult
    {
        public bool IsSuccess { get; set; }
        public string Description { get; set; } = null!;
        public int ErrorCode { get; set; }
        public string FileName { get; set; } = null!;
        public string BatchID { get; set; } = null!;
    }

    public interface ITeamPlusClient
    {
        Task<TeamPlusResult> SendMessageAsync(int channel, int employeeId, string message, CancellationToken cancellationToken = default(CancellationToken));
    }


    public class TeamPlusClient : ITeamPlusClient
    {
        private readonly HttpClient _httpClient;

        public TeamPlusClient(HttpClient httpClient)
        {
            this._httpClient = httpClient;
        }

        public async Task<TeamPlusResult> SendMessageAsync(int channel, int employeeId, string message, CancellationToken ct = default(CancellationToken))
        {
            var urlBuilder = new StringBuilder();
            urlBuilder.Append("/api/SendToTeamPlus");

            using (var request = new HttpRequestMessage())
            {
                var msg = new TeamPlusMessage { Channel = channel, EmployeeSerial = employeeId, Message = message };
                var json = JsonSerializer.Serialize(msg);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                request.Content = content;
                request.Method = new System.Net.Http.HttpMethod("POST");
                request.Headers.Accept.Add(System.Net.Http.Headers.MediaTypeWithQualityHeaderValue.Parse("application/json"));

                var url = urlBuilder.ToString();
                request.RequestUri = new System.Uri(url, System.UriKind.RelativeOrAbsolute);

                var response = await this._httpClient.SendAsync(request, HttpCompletionOption.ResponseHeadersRead, ct);

                var status = (int)response.StatusCode;
                if (status != 200)
                {
                    var responseData = response.Content == null ? null : await response.Content.ReadAsStringAsync();
                    throw new Exception($"The HTTP status code of the response was not expected ({status}).\n{responseData}");
                }

                var result = JsonSerializer.Deserialize<TeamPlusResult>(await response.Content.ReadAsStringAsync())!;
                return result;
            }
        }
    }
}
