using Scalar.AspNetCore;
using Strategy.Application;
using Strategy.Application.Interface;
using Strategy.Application.Strategies;
using Strategy.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();
builder.Services.AddControllers();

builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddApplication();

builder.Services.AddSingleton<IStrategyContext, StrategyContext>();

builder.Services.AddOpenApi();

var app = builder.Build();
app.MapOpenApi();
app.MapScalarApiReference();

app.Run();