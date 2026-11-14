using SocialNetwork.Auth.Contracts.Events;
using SocialNetwork.Auth.Repositories;
using SocialNetwork.Auth.Repositories.Outbox;
using SocialNetwork.EventBus;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

builder.Services.AddAuthRepositories(
    builder.Configuration.GetConnectionString("AuthDb")
        ?? throw new InvalidOperationException("Connection string 'AuthDb' is not configured."));

builder.AddRabbitMQClient("rabbitmq");
builder.Services.AddOutboxPublisher<OutboxStore>(AuthEvents.Exchange);

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
