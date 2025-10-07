using Microsoft.AspNetCore.ResponseCompression;
using Microsoft.AspNetCore.StaticFiles;
using Shithead.Server.Hubs;
using Shithead.Server.Pages;
using Shithead.Shared.Services;

var builder = WebApplication.CreateBuilder(args);

// Register for scoped services
builder.Services.AddScoped<IImageInputService, ImageInputService>();
builder.Services.AddScoped<IGenerateQRCodeService, GenerateQRCodeService>();

// Register for singleton services
builder.Services.AddSingleton<ISignalRConnectionService>(SignalRConnectionService.Instance);
builder.Services.AddSingleton<IGameCleanupService, GameCleanupService>();

// Register for hosted background services execution
builder.Services.AddHostedService(provider => (GameCleanupService)provider.GetRequiredService<IGameCleanupService>());

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveWebAssemblyComponents();

// Service declaration 
builder.Services.AddSignalR(option => {
    option.EnableDetailedErrors = true; // TODO: remove on production
    option.MaximumReceiveMessageSize = 100 * 1024 * 1024; // 100MB max SingalR receive data size.
    option.KeepAliveInterval = TimeSpan.FromSeconds(15);
    option.ClientTimeoutInterval = TimeSpan.FromSeconds(30);
});

builder.Services.AddResponseCompression(opts =>
{
    opts.MimeTypes = ResponseCompressionDefaults.MimeTypes.Concat(
        ["application/octet-stream"]);
});

// Adds new MIME type mappings
var provider = new FileExtensionContentTypeProvider();
provider.Mappings[".js"] = "text/javascript";

var app = builder.Build();
app.UseResponseCompression();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
}
else
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseStaticFiles(new StaticFileOptions
{
    ContentTypeProvider = provider
});

app.UseAntiforgery();

app.MapRazorComponents<App>()
   .AddInteractiveWebAssemblyRenderMode()
   .AddAdditionalAssemblies(typeof(Shithead.Client._Imports).Assembly);

app.MapHub<GameHub>("/gamehub");

app.Run();