using SocialNetwork.Auth.Api.ExceptionHandling;
using SocialNetwork.Auth.Contracts.Events;
using SocialNetwork.Auth.Repositories;
using SocialNetwork.Auth.Repositories.Outbox;
using SocialNetwork.Auth.Services;
using SocialNetwork.Localization;
using SocialNetwork.EventBus;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddExceptionHandler<AuthExceptionHandler>();
builder.Services.AddProblemDetails();

builder.Services.AddAuthRepositories(
    builder.Configuration.GetConnectionString("AuthDb")
        ?? throw new InvalidOperationException("Connection string 'AuthDb' is not configured."));

builder.Services.AddAuthServices();

builder.AddRabbitMQClient("rabbitmq");
builder.Services.AddOutboxPublisher<OutboxStore>(AuthEvents.Exchange);

builder.Services.AddSocialNetworkLocalization();

var app = builder.Build();

app.UseSocialNetworkLocalization();
app.UseExceptionHandler();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
else
{
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllers();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
