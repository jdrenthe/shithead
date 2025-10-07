using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using Shithead.Shared.Services;

var builder = WebAssemblyHostBuilder.CreateDefault(args);

// Register for scoped services
builder.Services.AddScoped<IImageInputService, ImageInputService>();
builder.Services.AddScoped<IGenerateQRCodeService, GenerateQRCodeService>();

// Register for singleton services
builder.Services.AddSingleton<ISignalRConnectionService>(SignalRConnectionService.Instance);

await builder.Build().RunAsync();