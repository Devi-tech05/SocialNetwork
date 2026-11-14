using SocialNetwork.Profile.Infrastructure;
using SocialNetwork.Profile.Application;

var builder = WebApplication.CreateBuilder(args);

builder.AddRabbitMQClient("rabbitmq");

builder.Services.AddControllersWithViews();

builder.Services.AddProfileApplication();
builder.Services.AddProfileInfrastructure(
    builder.Configuration.GetConnectionString("ProfileDb")
        ?? throw new InvalidOperationException("Connection string 'ProfileDb' is not configured."));

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
