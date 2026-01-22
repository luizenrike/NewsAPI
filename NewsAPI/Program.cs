using NewsAPI.Domain.Interfaces;
using NewsAPI.Domain.Services;
using NewsAPI.Infra.Cache;
using NewsAPI.Infra.ExternalServices;
using NewsAPI.Infra.Settings;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddSingleton<IRegeditManager, RegeditManager>();
builder.Services.AddMemoryCache();

builder.Services.AddScoped<ICacheService, CacheService>();
builder.Services.AddScoped<INewsService, NewsService>();
builder.Services.AddHttpClient<IAPITubeService, APITubeService>();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();