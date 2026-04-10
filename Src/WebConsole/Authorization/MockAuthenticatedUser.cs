using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.Options;
using System.Security.Claims;
using System.Text.Encodings.Web;

namespace WebConsole.Authorization
{
    public class MockAuthenticatedUser : AuthenticationHandler<AuthenticationSchemeOptions>
    {
        //總經理
        //const string userId = "14555";
        //const string employeeId = "14555";
        //const string userName = "蕭國智";

        //副總經理
        //const string userId = "14005";
        //const string employeeId = "14005";
        //const string userName = "牛莒淵";

        //資管中心經理
        //const string userId = "7634";
        //const string employeeId = "7634";
        //const string userName = "林純琿";

        //const string userId = "9006";
        //const string employeeId = "9006";
        //const string userName = "郭榮雄";

        //const string userId = "7807";
        //const string employeeId = "7807";
        //const string userName = "蔡明釆";

        //const string userId = "13607";
        //const string employeeId = "13607";
        //const string userName = "歐俊逸";

        //const string userId = "7753";
        //const string employeeId = "7753";
        //const string userName = "李意揚";

        //const string userId = "14519";
        //const string employeeId = "14519";
        //const string userName = "許佳惠";

        //const string userId = "7701";
        //const string employeeId = "7701";
        //const string userName = "蘇成琛";

        const string userId = "12885";
        const string employeeId = "12885";
        const string userName = "林品均";

        //const string userId = "11114";
        //const string employeeId = "11114";
        //const string userName = "陳彥霖";

        //const string userId = "1";
        //const string employeeId = "12065";
        //const string userName = "Admin";

        public MockAuthenticatedUser(
          IOptionsMonitor<AuthenticationSchemeOptions> options,
          ILoggerFactory logger,
          UrlEncoder encoder,
          ISystemClock clock)
          : base(options, logger, encoder, clock) { }

        protected override Task<AuthenticateResult> HandleAuthenticateAsync()
        {
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, userId),
                new Claim(ClaimTypes.Name, userName),
                new Claim("sub", userId),
                new Claim("employeeid", employeeId),

                new Claim("permission", SitePermissions.Workflow_Login),
                new Claim("permission", SitePermissions.Workflow_Admin),
                new Claim("permission", SitePermissions.Workflow_CrossSelect),
            };

            var identity = new ClaimsIdentity(claims, Scheme.Name);
            var principal = new ClaimsPrincipal(identity);
            var ticket = new AuthenticationTicket(principal, Scheme.Name);

            return Task.FromResult(AuthenticateResult.Success(ticket));
        }
    }
}
