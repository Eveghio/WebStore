using Microsoft.EntityFrameworkCore;
using NotificationService.API.Endpoints;
using NotificationService.Application.EventHandlers;
using NotificationService.Application.Services;
using NotificationService.Domain.Interfaces;
using NotificationService.Infrastructure.Messaging;
using NotificationService.Infrastructure.Persistence;
using NotificationService.Infrastructure.Senders;
using WebStore.SharedKernel;

var builder = WebApplication.CreateBuilder(args);

// ── Database ──────────────────────────────────────────────────────────────────
builder.Services.AddDbContext<NotificationDbContext>(opts =>
    opts.UseSqlServer(builder.Configuration.GetConnectionString("NotificationDb")));

// ── Repositories & UoW ───────────────────────────────────────────────────────
builder.Services.AddScoped<INotificationRepository, NotificationRepository>();
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

// ── Senders ───────────────────────────────────────────────────────────────────
builder.Services.AddScoped<INotificationSender, EmailSender>();

// ── Application services ──────────────────────────────────────────────────────
builder.Services.AddScoped<NotificationAppService>();
builder.Services.AddScoped<OrderPlacedEventHandler>();
builder.Services.AddScoped<UserRegisteredEventHandler>();

// ── RabbitMQ consumer (hosted service) ───────────────────────────────────────
builder.Services.Configure<RabbitMqOptions>(builder.Configuration.GetSection("RabbitMq"));
builder.Services.AddHostedService<RabbitMqConsumer>();

// ── Swagger ───────────────────────────────────────────────────────────────────
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// ── Migrations on startup ─────────────────────────────────────────────────────
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<NotificationDbContext>();
    await db.Database.MigrateAsync();
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.MapNotificationEndpoints();
app.Run();