using MindAttic.Components.Electron.Host;
using Unstuck.Contract;
using Unstuck.Core.Recovery;
using Unstuck.Core.Settings;

namespace Unstuck.UiHost;

public static class UiHostServices
{
    /// <summary>The contract and what it runs on: the recovery, its report files, the settings file, the desktop,
    /// the global hotkeys and the Start Menu shortcut.</summary>
    public static WebApplicationBuilder AddUnstuck(
        this WebApplicationBuilder builder,
        IRecoveryRunner runner,
        ReportFiles reports,
        IDesktop desktop,
        CreateHotkeyRegistrar createRegistrar,
        HotkeyPolicy hotkeys,
        StartupOptions startup)
    {
        builder.AddContract<IUnstuckMethods, AppMethods>();
        builder.Services.AddSingleton(runner);
        builder.Services.AddSingleton(reports);
        builder.Services.AddSingleton(desktop);
        builder.Services.AddSingleton(createRegistrar);
        builder.Services.AddSingleton(hotkeys);
        builder.Services.AddSingleton(startup);
        builder.Services.AddSingleton<SettingsService>(_ => new SettingsService());
        builder.Services.AddSingleton<RecoveryService>();
        builder.Services.AddHostedService(services => services.GetRequiredService<RecoveryService>());
        builder.Services.AddHostedService<ReportsStatePublisher>();
        builder.Services.AddHostedService<HotkeysService>();
        builder.Services.AddHostedService<StartupService>();
        return builder;
    }
}
