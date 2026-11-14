using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using SocialNetwork.Messaging.Api;
using SocialNetwork.Messaging.Api.Authentication;
using SocialNetwork.Messaging.Api.Integration.RabbitMq;
using SocialNetwork.Messaging.Repositories;
using SocialNetwork.Messaging.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddMessagingServices();
builder.Services.AddMessagingPersistence(
    builder.Configuration.GetConnectionString("MessagingDb")
        ?? throw new InvalidOperationException("Connection string 'MessagingDb' is not configured."));

builder.Services.AddMessagingRabbitMq(builder.Configuration);

builder.Services
    .AddAuthentication(IdentityBearerAuthenticationHandler.SchemeName)
    .AddScheme<AuthenticationSchemeOptions, IdentityBearerAuthenticationHandler>(
        IdentityBearerAuthenticationHandler.SchemeName, configureOptions: null);

var sessionPolicy = new AuthorizationPolicyBuilder(IdentityBearerAuthenticationHandler.SchemeName)
    .RequireAuthenticatedUser()
    .RequireAssertion(context =>
        !context.User.HasClaim(IdentityBearerAuthenticationHandler.MustChangePasswordClaim, "true"))
    .Build();

builder.Services.AddAuthorization(options =>
{
    options.DefaultPolicy = sessionPolicy;
    options.FallbackPolicy = sessionPolicy;
});

builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<MessagingExceptionHandler>();
builder.Services.AddOpenApi();

var app = builder.Build();

app.UseExceptionHandler();
app.UseStatusCodePages();
app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi().AllowAnonymous();
}

app.MapControllers();

app.Run();

public partial class Program;
