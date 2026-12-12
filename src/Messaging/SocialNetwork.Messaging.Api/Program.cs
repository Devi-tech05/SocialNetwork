using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.IdentityModel.Tokens;
using SocialNetwork.Auth.Contracts.Authentication;
using SocialNetwork.Messaging.Api;
using SocialNetwork.Messaging.Repositories.RabbitMq;
using SocialNetwork.Messaging.Repositories;
using SocialNetwork.Messaging.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddMessagingServices();
builder.Services.AddMessagingPersistence(
    builder.Configuration.GetConnectionString("MessagingDb")
        ?? throw new InvalidOperationException("Connection string 'MessagingDb' is not configured."));

builder.AddMessagingRabbitMq();

var jwt = builder.Configuration.GetSection(JwtOptions.SectionName).Get<JwtOptions>() ?? new JwtOptions();
var signingKey = Encoding.UTF8.GetBytes(jwt.Key);

// HS256-ს მინიმუმ 256-ბიტიანი გასაღები სჭირდება.
if (signingKey.Length < 32)
{
    throw new InvalidOperationException("'Jwt:Key' is not configured or is shorter than 32 bytes.");
}

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.MapInboundClaims = false;
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidIssuer = jwt.Issuer,
            ValidAudience = jwt.Audience,
            IssuerSigningKey = new SymmetricSecurityKey(signingKey),
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ClockSkew = TimeSpan.FromSeconds(30),
            NameClaimType = AuthClaimNames.Subject,
            RoleClaimType = AuthClaimNames.Role
        };
    });

var activeUserPolicy = new AuthorizationPolicyBuilder(JwtBearerDefaults.AuthenticationScheme)
    .RequireAuthenticatedUser()
    .RequireAssertion(context => !context.User.HasClaim(claim =>
        claim.Type == AuthClaimNames.MustChangePassword
        && string.Equals(claim.Value, "true", StringComparison.OrdinalIgnoreCase)))
    .Build();

builder.Services.AddAuthorization(options =>
{
    options.DefaultPolicy = activeUserPolicy;
    options.FallbackPolicy = activeUserPolicy;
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
