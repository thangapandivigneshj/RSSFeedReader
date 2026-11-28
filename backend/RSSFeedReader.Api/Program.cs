using RSSFeedReader.Api.Models;
using RSSFeedReader.Api.Services;

var builder = WebApplication.CreateBuilder(args);

const string FrontendCorsPolicy = "LocalFrontend";

builder.Services.AddCors(options =>
{
    options.AddPolicy(FrontendCorsPolicy, policy =>
    {
        policy
            .WithOrigins("http://localhost:5213", "https://localhost:7025")
            .WithMethods("GET", "POST")
            .WithHeaders("Content-Type");
    });
});

builder.Services.AddSingleton<SubscriptionStore>();

var app = builder.Build();

app.UseCors(FrontendCorsPolicy);

app.MapGet("/api/subscriptions", (SubscriptionStore store) => Results.Ok(store.GetAll()));

app.MapPost("/api/subscriptions", (AddSubscriptionRequest? request, SubscriptionStore store) =>
{
    var url = request?.Url;
    if (string.IsNullOrWhiteSpace(url))
    {
        return Results.Problem(
            title: "Invalid subscription",
            detail: "URL text must not be empty or whitespace.",
            statusCode: StatusCodes.Status400BadRequest);
    }

    var subscription = store.Add(url);
    return Results.Created("/api/subscriptions", subscription);
});

app.Run();

public partial class Program { }

public sealed record AddSubscriptionRequest(string? Url);
