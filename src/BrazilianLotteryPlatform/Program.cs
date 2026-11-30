using BrazilianLotteryPlatform.Application.Extensions;
using BrazilianLotteryPlatform.Infrastructure.Extensions;
using BrazilianLotteryPlatform.Infrastructure.Logging;
using BrazilianLotteryPlatform.Presentation.Mcp.Tools;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services
    .AddInfrastructure(builder.Configuration)
    .AddApplication()
    .AddMcpServer()
    .WithHttpTransport(options =>
    {
        options.Stateless = true;
    })
    .WithTools<HealthTools>()
    .WithTools<LotteryConfigTools>()
    .WithTools<LotteryGameTools>()
    .WithTools<LotteryHistoryTools>()
    .WithTools<LotteryOptimizationTools>();

WebApplication app = builder.Build();

app.UseMiddleware<LoggingMiddleware>();

app.MapMcp("/mcp");

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
