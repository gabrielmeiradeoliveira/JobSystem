using Google.Cloud.PubSub.V1;
using JobSystem.Application.Interface.Messaging;
using JobSystem.Application.Interface.Persistence;
using JobSystem.Application.Interface.Repositories;
using JobSystem.Infrastructure.Messaging;
using JobSystem.Infrastructure.Persistence;
using JobSystem.Infrastructure.Persistence.Repository;
using JobSystem.Worker;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

var builder = Host.CreateApplicationBuilder(args);

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(
        builder.Configuration.GetConnectionString("Postgres")
    ));

Environment.SetEnvironmentVariable(
    "PUBSUB_EMULATOR_HOST",
    builder.Configuration["PubSub:EmulatorHost"]
);

builder.Services.AddSingleton<PublisherClient>(_ =>
{
    var config = builder.Configuration;

    var topicName = TopicName.FromProjectTopic(
        config["PubSub:ProjectId"],
        config["PubSub:Topic"]
    );

    return PublisherClient.CreateAsync(topicName).Result;
});

builder.Services.AddSingleton<IJobPublisher, PubSubPublisher>();
builder.Services.AddScoped<IOutboxRepository, OutboxRepository>();
builder.Services.AddScoped<IUnitOfWork, EfUnitOfWork>();
builder.Services.AddHostedService<OutboxPublisherWorker>();

var app = builder.Build();

await app.RunAsync();
