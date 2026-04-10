// See https://aka.ms/new-console-template for more information

using Workflow.Infrastructure;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

var configuration = new ConfigurationBuilder()
    .AddJsonFile($"appsettings.json", true, true)
    .Build();

var connectionString = configuration.GetValue<string>("ConnectionString");

var loggerFactory = LoggerFactory.Create(builder => { builder.AddConsole(); });

var optionsBuilder = new DbContextOptionsBuilder<WorkflowContext>()
    .UseLoggerFactory(loggerFactory)
    .UseSqlServer(connectionString);

using (var db = new WorkflowContext(optionsBuilder.Options))
{
    db.Database.EnsureDeleted();
    db.Database.EnsureCreated();

    db.SaveChanges();

    //初始化資料
    //var files = Directory.GetFiles(@".\DMLs");
    //foreach (var file in files)
    //{
    //    Console.WriteLine($@"Execute Sql - {file}");

    //    var path = Path.Combine(file);
    //    var dml = File.ReadAllText(path);
    //    db.Database.ExecuteSqlRaw(dml);
    //}
}