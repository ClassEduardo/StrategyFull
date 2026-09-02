using Strategy.Application;
using Strategy.Application.Interface;
using Strategy.Application.Strategies;
using Strategy.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddApplication();

builder.Services.AddSingleton<IMessageStrategyFactory, MessageStrategyFactory>();

builder.Services.AddOpenApi();

var app = builder.Build();

app.Run();