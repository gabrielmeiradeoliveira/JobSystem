using Microsoft.EntityFrameworkCore;
using JobSystem.Infrastructure.Persistence;
using JobSystem.Infrastructure.Persistence.Repository;
using JobSystem.Application.Interface.Repositories;
using JobSystem.Application.Interface.Persistence;
using JobSystem.Application.Interface.Service;
using JobSystem.Application.Services;
using JobSystem.Application.Interface.Messaging;
using JobSystem.Infrastructure.Messaging;
using Google.Cloud.PubSub.V1;

var builder = WebApplication.CreateBuilder(args);

// Controllers
builder.Services.AddControllers();

// Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Database
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(
        builder.Configuration.GetConnectionString("Postgres")
    ));

// Configurar Pub/Sub Emulator
Environment.SetEnvironmentVariable(
    "PUBSUB_EMULATOR_HOST",
    builder.Configuration["PubSub:EmulatorHost"]
);

// Registrar PublisherClient
builder.Services.AddSingleton<PublisherClient>(sp =>
{
    var config = builder.Configuration;

    var topicName = TopicName.FromProjectTopic(
        config["PubSub:ProjectId"],
        config["PubSub:Topic"]
    );

    return PublisherClient.CreateAsync(topicName).Result;
});

// Pub/Sub Publisher
builder.Services.AddSingleton<IJobPublisher, PubSubPublisher>();

// Repositories
builder.Services.AddScoped<IJobRepository, JobRepository>();
builder.Services.AddScoped<IOutboxRepository, OutboxRepository>();
builder.Services.AddScoped<IUnitOfWork, EfUnitOfWork>();

// Services
builder.Services.AddScoped<IJobService, JobService>();

var app = builder.Build();

// Middleware
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.MapControllers();

app.Run();
