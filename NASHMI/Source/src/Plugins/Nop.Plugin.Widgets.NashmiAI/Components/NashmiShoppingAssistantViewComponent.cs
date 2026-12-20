using Microsoft.AspNetCore.Mvc;
using Nop.Core;
using Nop.Services.Configuration;
using Nop.Services.Plugins;

namespace Nop.Plugin.Widgets.NashmiAI.Components;

public sealed class NashmiShoppingAssistantViewComponent(
    IPluginService plugins, ISettingService settings, IWorkContext work) : ViewComponent
{
    public async Task<IViewComponentResult> InvokeAsync()
    {
        var controller = RouteData.Values["controller"]?.ToString();
        if (controller is "Install" ||
            await plugins.GetPluginDescriptorBySystemNameAsync<NashmiAiPlugin>(NashmiAiPlugin.SystemName) == null ||
            !(await settings.LoadSettingAsync<NashmiAiSettings>()).Enabled)
            return Content(string.Empty);

        var language = await work.GetWorkingLanguageAsync();
        var arabic = language.LanguageCulture.StartsWith("ar", StringComparison.OrdinalIgnoreCase);
        return View("~/Plugins/Widgets.NashmiAI/Views/Assistant.cshtml", arabic);
    }
}
