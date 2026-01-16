using System;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Hosting;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet("/", () =>
{
    string message = Environment.GetEnvironmentVariable("APP_MESSAGE") ?? "No message configured";
    return $"Hello from Docker + .NET! Message: {message}";
});

app.MapGet("/health", () => "Healthy");

app.Run();