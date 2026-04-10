using Autofac;
using Autofac.Extensions.DependencyInjection;
using FluentValidation;
using GraphiQl;
using Microsoft.AspNetCore.Mvc;
using Serilog;
using Webapi.AutofacModules;
using WebApi.Validations;

//test
var builder = WebApplication.CreateBuilder(args);

builder.Host
    .UseSerilog((ctx, lc) => lc.ReadFrom.Configuration(ctx.Configuration))
    .UseServiceProviderFactory(new AutofacServiceProviderFactory())
    .ConfigureContainer<ContainerBuilder>(builder => builder
        .RegisterModule(new ApplicationModule())
        .RegisterModule(new MediatorModule())
    );

// Add services to the container.
builder.Services.Configure<ApiBehaviorOptions>(options =>
{
    //關閉Model自動驗證
    options.SuppressModelStateInvalidFilter = true;
});

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddCustomServices(builder.Configuration, builder.Environment);

var app = builder.Build();

app.UseSerilogRequestLogging();

#region GraphiQl

app.UseGraphiQl("/graphql", "../api/graphql");

#endregion

#region Swagger

app.UseOpenApi();
app.UseSwaggerUi3();
app.UseReDoc(config =>
{
    config.Path = "/redoc";
});


#endregion

#region FluentValidation

ValidatorOptions.Global.LanguageManager = new CustomLanguageManager();
ValidatorOptions.Global.DisplayNameResolver = (type, memberInfo, expression) => 
    ValidatorOptions.Global.PropertyNameResolver(type, memberInfo, expression);

#endregion

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
