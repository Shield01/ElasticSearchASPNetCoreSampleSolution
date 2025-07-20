using ElasticSearchASPNetCoreSample.Configuration;
using ElasticSearchASPNetCoreSample.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddSingleton<IElasticService, ElasticService>();

builder.Services.Configure<ElasticSettings>(builder.Configuration.GetSection("ElasticSettings"));

builder.Services.AddControllers();

var app = builder.Build();

// Configure the HTTP request pipeline.

app.UseAuthorization();

app.MapControllers();

app.MapGet("/", async (HttpContext context) =>
{
    await context.Response.WriteAsync("Hello Elastic search sample");
});

app.Run();
