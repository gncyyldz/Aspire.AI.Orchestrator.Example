using ArticleSummarizer.Api.Services;
using Microsoft.AspNetCore.Mvc;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddHttpClient("content-source", configure =>
{
    configure.BaseAddress = new Uri("https+http://content-source");
});

builder.Services.AddSingleton<ContentSummaryService>();

builder.AddOpenAIClient("ai-model")
       .AddChatClient();

builder.AddServiceDefaults();
var app = builder.Build();

app.MapDefaultEndpoints();

app.MapGet("/", ([FromQuery()] string url, ContentSummaryService contentSummaryService) =>
{
    return contentSummaryService.SummarizeContentAsync(url);
});

app.Run();