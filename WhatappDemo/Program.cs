using Messaging.Application.Services;
using Messaging.Core;
using Messaging.Core.Models;
using Messaging.Infrastructure.Data;
using Messaging.Infrastructure.Queue;
using Messaging.Infrastructure.Repositories;
using Messaging.WhatsApp;
using Microsoft.EntityFrameworkCore;
using WhatappDemo.Hubs;
using WhatappDemo.Services;

var builder = WebApplication.CreateBuilder(args);

// Add Database Context
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<MessagingDbContext>(options =>
    options.UseSqlServer(connectionString, b => b.MigrationsAssembly("Messaging.Infrastructure")));

// Add Config Options
builder.Services.Configure<WhatsAppSettings>(builder.Configuration.GetSection("WhatsApp"));

// Register Core Interfaces & WhatsApp Provider
builder.Services.AddHttpClient<WhatsAppApiClient>();
builder.Services.AddTransient<IMessageProvider, WhatsAppProvider>();
builder.Services.AddTransient<IMessageParser, WhatsAppMessageParser>();

// Register Repositories
builder.Services.AddScoped<ContactRepository>();
builder.Services.AddScoped<ConversationRepository>();
builder.Services.AddScoped<MessageRepository>();
builder.Services.AddScoped<WhatsAppConfigurationRepository>();

// Register Application Services
builder.Services.AddScoped<MessagingOrchestrator>();
builder.Services.AddScoped<MessageSenderService>();

// Register Webhook Queue as Singleton
builder.Services.AddSingleton<WebhookQueue<WebhookPayload>>();

// Register Background Services
builder.Services.AddHostedService<MessageProcessingService>();

// Register SignalR
builder.Services.AddSignalR();
builder.Services.AddScoped<IMessageEventPublisher, SignalRMessagePublisher>();

// Add Controllers and Swagger
builder.Services.AddControllers().AddJsonOptions(options =>
{
    options.JsonSerializerOptions.ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles;
});
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Configure CORS for React UI
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowReactApp", policy =>
    {
        policy.WithOrigins("http://localhost:5173", "http://localhost:5174")
              .AllowAnyHeader()
              .AllowAnyMethod()
              .AllowCredentials();
    });
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors("AllowReactApp");
app.UseAuthorization();
app.MapControllers();
app.MapHub<ChatHub>("/chathub");

// Run locally on port 5000 so it can be exposed using ngrok
app.Run("http://localhost:5000");
