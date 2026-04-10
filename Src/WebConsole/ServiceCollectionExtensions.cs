using BlazorPro.BlazorSize;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Localization;
using System.Globalization;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Telerik.Blazor.Services;
using WebConsole.Authorization;
using WebConsole.Infrastructure.Codes;
using WebConsole.Infrastructure.Services.FileStorage;
using WebConsole.Infrastructure.Services.Leave;
using WebConsole.Infrastructure.Services.Workflow;
using WebConsole.Reports;
using WebConsole.Resources;

public class OIDCSetting
{
    public const string Position = "OIDC";

    public string Authority { get; set; } = null!;
    public string ClientId { get; set; } = null!;
    public string ClientSecret { get; set; } = null!;
    public bool ForceLogin { get; set; }
}

public class WorkflowSetting
{
    public const string Position = "Workflow";
    public string WebapiBaseUrl { get; set; } = null!;
}

public class FileStorageSetting
{
    public const string Position = "FileStorage";
    public string WebapiBaseUrl { get; set; } = null!;
}

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddCustomServices(this IServiceCollection services, IConfiguration configuration)
    {
        #region Blazor

        services.AddScoped<INotificationService, NotificationService>();
        services.AddScoped<IProcessBlock, ProcessBlock>();
        services.AddScoped<ResizeListener>();

        #endregion

        #region Localization

        services.AddSingleton(typeof(ITelerikStringLocalizer), typeof(TelerikResxLocalizer));

        services.AddLocalization(options => options.ResourcesPath = "Resources");
        services.Configure<RequestLocalizationOptions>(options =>
        {
            // define the list of cultures your app will support
            var supportedCultures = new List<CultureInfo>()
            {
                new CultureInfo("en-US"),
                new CultureInfo("zh-TW"),
            };

            // set the default culture
            options.DefaultRequestCulture = new RequestCulture("zh-TW");

            options.SupportedCultures = supportedCultures;
            options.SupportedUICultures = supportedCultures;
        });

        #endregion

        #region OIDC

        var oidcSection = configuration.GetSection(OIDCSetting.Position);

        if (oidcSection.Exists())
        {
            JwtSecurityTokenHandler.DefaultMapInboundClaims = false;

            var oidcSetting = oidcSection.Get<OIDCSetting>();

            services.AddAuthentication(options =>
            {
                options.DefaultScheme = "Cookies";
                options.DefaultChallengeScheme = "oidc";
            })
            .AddCookie("Cookies")
            .AddOpenIdConnect("oidc", options =>
            {
                //忽略call odic api ssl憑證
                HttpClientHandler handler = new HttpClientHandler();
                handler.ServerCertificateCustomValidationCallback = HttpClientHandler.DangerousAcceptAnyServerCertificateValidator;
                options.BackchannelHttpHandler = handler;

                options.Authority = oidcSetting.Authority;

                options.ClientId = oidcSetting.ClientId;
                options.ClientSecret = oidcSetting.ClientSecret;
                options.ResponseType = "code";

                options.Scope.Add("permission");
                options.GetClaimsFromUserInfoEndpoint = true;
                options.SaveTokens = true;

                options.ClaimActions.MapJsonKey(ClaimTypes.Name, "name");
                options.ClaimActions.MapJsonKey("permission", "permission");
                options.ClaimActions.MapJsonKey("employeeid", "sub");

                //不論SSO是否已經登入,強制登入(但如果已經登入此系統,而沒登出,因系統cookie故這種情況無效)
                if (oidcSetting.ForceLogin)
                {
                    options.Prompt = "login";
                }
            });

        }
        else
        {
            services.AddAuthentication("BasicAuthentication")
                .AddScheme<AuthenticationSchemeOptions, MockAuthenticatedUser>("BasicAuthentication", null);
        }

        services.AddSingleton<IAuthorizationPolicyProvider, SitePolicyProvider>();
        services.AddSingleton<IAuthorizationHandler, SiteAuthorizationHandler>();

        #endregion

        #region Webapi

        var opt = configuration.GetSection(WorkflowSetting.Position).Get<WorkflowSetting>();

        services.AddHttpClient<IWorkflowClient, WorkflowClient>(c =>
        {
            c.BaseAddress = new Uri(opt.WebapiBaseUrl);
        }).ConfigurePrimaryHttpMessageHandler(_ =>
        {
            var handler = new HttpClientHandler();
            handler.ServerCertificateCustomValidationCallback = HttpClientHandler.DangerousAcceptAnyServerCertificateValidator;
            return handler;
        });

        services.AddHttpClient<IWorkflowQueryExecutor, WorkflowQueryExecutor>(c =>
        {
            c.BaseAddress = new Uri(opt.WebapiBaseUrl);
        }).ConfigurePrimaryHttpMessageHandler(_ =>
        {
            var handler = new HttpClientHandler();
            handler.ServerCertificateCustomValidationCallback = HttpClientHandler.DangerousAcceptAnyServerCertificateValidator;
            return handler;
        });

        var fileStorageSetting = configuration.GetSection(FileStorageSetting.Position).Get<FileStorageSetting>();

        services.AddHttpClient<IFileStorageClient, FileStorageClient>(c =>
        {
            c.BaseAddress = new Uri(fileStorageSetting.WebapiBaseUrl);
        }).ConfigurePrimaryHttpMessageHandler(_ =>
        {
            var handler = new HttpClientHandler();
            handler.ServerCertificateCustomValidationCallback = HttpClientHandler.DangerousAcceptAnyServerCertificateValidator;
            return handler;
        });

        services.AddHttpClient<IFileStorageQueryExecutor, FileStorageQueryExecutor>(c =>
        {
            c.BaseAddress = new Uri(fileStorageSetting.WebapiBaseUrl);
        }).ConfigurePrimaryHttpMessageHandler(_ =>
        {
            var handler = new HttpClientHandler();
            handler.ServerCertificateCustomValidationCallback = HttpClientHandler.DangerousAcceptAnyServerCertificateValidator;
            return handler;
        });

        #endregion

        #region ActiveReport

        services.AddScoped<IReportSourceResolver, ReportSourceResolver>();
        services.Scan(scan => scan
            .FromCallingAssembly()
            .AddClasses(classes => classes.Where(type => type.Name.EndsWith("ReportSource")))
            .AsImplementedInterfaces()
            .WithTransientLifetime());

        #endregion

        return services;
    }
}
