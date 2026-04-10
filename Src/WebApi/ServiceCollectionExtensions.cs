using Workflow.Application.BackgroundServices;
using Workflow.Application.Queries;
using Workflow.Application.Queries.Queries.GraphQL;
using Workflow.Domain.Model;
using Workflow.Infrastructure;
using Workflow.Infrastructure.Services;
using Workflow.Resources;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;
using WebApi.Filters;
using WebApi.Infrastructure.BackgroundServices;

namespace Microsoft.Extensions.DependencyInjection
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddCustomServices(this IServiceCollection services, IConfiguration configuration, IWebHostEnvironment environment)
        {
            #region EntityFramework

            if(configuration.GetSection("TIASConnectionString").Exists())
            {
                services.AddScoped<ITIASDAL>(x => new TIASDAL(configuration["TIASConnectionString"]));
            }
            else
            {
                services.AddTransient<ITIASDAL, MockTIASDAL>();
            }

            services.AddDbContext<IWorkflowContext, WorkflowContext>(options =>
            {
                options.UseSqlServer(configuration["ConnectionString"]);
            }, ServiceLifetime.Scoped);


            services.AddDbContext<WorkflowQueryContext>(options =>
            {
                options.UseQueryTrackingBehavior(QueryTrackingBehavior.NoTracking);
                options.UseSqlServer(configuration["ConnectionString"]);
            }, ServiceLifetime.Scoped);

            #endregion

            #region Swagger

            services.AddOpenApiDocument(config =>
            {
                config.DocumentName = "v1";
                config.Title = "WebApi";
                config.DefaultResponseReferenceTypeNullHandling = NJsonSchema.Generation.ReferenceTypeNullHandling.Null;      
            });

            #endregion

            #region GraphQL

            services.AddGraphQL(configuration);

            #endregion

            #region Webapi

            services.AddControllers(options =>
            {
                options.Filters.Add(typeof(HttpGlobalExceptionFilter));
                options.SuppressImplicitRequiredAttributeForNonNullableReferenceTypes = false;
            })
            //.SetCompatibilityVersion(CompatibilityVersion.Version_3_0) 
            .AddNewtonsoftJson();

            #endregion

            #region Resources

            services.AddLocalization();
            services.AddScoped<IMessageLocalizerService, MessageLocalizerService>(provider =>
                new MessageLocalizerService(provider.GetRequiredService<IStringLocalizerFactory>(), environment.EnvironmentName)
            );

            #endregion

            #region Mail

            var mailSection = configuration.GetSection(MailSetting.SectionName);

            if (mailSection.Exists())
            {
                var mailSetting = mailSection.Get<MailSetting>();
                services.AddScoped<ISMTPService>(x => new SMTPService(x.GetService<ILogger<SMTPService>>()!, mailSetting));
            }
            else
            {
                services.AddScoped<ISMTPService, EmptySMTPService>();
            }

            #endregion

            #region TeamPlus

            var teamPlusSection = configuration.GetSection(TeamPlusSetting.SectionName);

            if (teamPlusSection.Exists())
            {
                var teamPlusSetting = teamPlusSection.Get<TeamPlusSetting>();

                services.AddHttpClient<ITeamPlusClient, TeamPlusClient>(c =>
                {
                    c.BaseAddress = new Uri(teamPlusSetting.WebapiBaseUrl);
                }).ConfigurePrimaryHttpMessageHandler(_ =>
                {
                    var handler = new HttpClientHandler();
                    handler.ServerCertificateCustomValidationCallback = HttpClientHandler.DangerousAcceptAnyServerCertificateValidator;
                    return handler;
                });

                services.AddScoped<ITeamPlusService>(x => {
                    var logger = x.GetService<ILogger<TeamPlusService>>()!;
                    var client = x.GetService<ITeamPlusClient>()!;
                    return new TeamPlusService(teamPlusSetting.Channel, logger, client);
                });
            }
            else
            {
                services.AddScoped<ITeamPlusService, EmptyTeamPlusService>();
            }

            #endregion

            #region BackgroundTask

            services.AddHostedService<BackgroundTaskQueueHostedService>();
            services.AddSingleton<IBackgroundTaskQueue, BackgroundTaskQueue>();
            services.AddSingleton<IBackgroundTask, BackgroundTask>();

            #endregion

            return services;
        }
    }
}
