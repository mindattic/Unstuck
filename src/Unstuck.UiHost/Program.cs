using Unstuck.Contract;
using Unstuck.UiHost;
using MindAttic.Components.Electron.Host;

var builder = WebApplication.CreateBuilder(args);
builder.AddElectronHost(host => host.SingleInstance = true);
builder.AddContract<IUnstuckMethods, AppMethods>();
builder.Services.AddHostedService<HotkeysStatePublisher>();

var app = builder.Build();
app.MapElectronHost();
app.Run();
