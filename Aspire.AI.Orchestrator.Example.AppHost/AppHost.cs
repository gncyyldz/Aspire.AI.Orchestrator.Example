var builder = DistributedApplication.CreateBuilder(args);

var contentService = builder.AddExternalService("content-source", new Uri("https://www.gencayyildiz.com/blog/"));

var aiModel = builder.AddConnectionString("ai-model");

builder.AddProject<Projects.ArticleSummarizer_Api>("articlesummarizer-api")
    .WithReference(contentService)
    .WithReference(aiModel);

builder.Build().Run();