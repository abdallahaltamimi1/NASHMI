using Nop.Services.Helpers;
using Nop.Core.Configuration;
using Nop.Services.Cms;
using Nop.Services.Configuration;
using Nop.Services.Plugins;

namespace Nop.Plugin.Widgets.NashmiAI;

public sealed class NashmiAiSettings : ISettings
{
    public bool Enabled { get; set; }
    public string Model { get; set; } = "gemma3:4b";
}

public sealed class NashmiAiPlugin(IWebHelper web, ISettingService settings) : BasePlugin, IWidgetPlugin
{
    public const string SystemName = "Widgets.NashmiAI";
    public bool HideInWidgetList => false;

    public override string GetConfigurationPageUrl() => $"{web.GetStoreLocation()}Admin/NashmiAI/Configure";

    public Task<IList<string>> GetWidgetZonesAsync() => Task.FromResult<IList<string>>([]);

    public Type GetWidgetViewComponent(string widgetZone) => throw new NotSupportedException();

    public override async Task InstallAsync()
    {
        await settings.SaveSettingAsync(new NashmiAiSettings());
        await base.InstallAsync();
    }

    public override async Task UninstallAsync()
    {
        await settings.DeleteSettingAsync<NashmiAiSettings>();
        await base.UninstallAsync();
    }
}
