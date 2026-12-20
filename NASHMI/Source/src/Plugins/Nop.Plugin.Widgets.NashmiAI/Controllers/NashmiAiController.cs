using Microsoft.AspNetCore.Mvc;
using Nop.Services.Configuration;
using Nop.Services.Messages;
using Nop.Services.Plugins;
using Nop.Services.Security;
using Nop.Web.Framework;
using Nop.Web.Framework.Controllers;
using Nop.Web.Framework.Mvc.Filters;

namespace Nop.Plugin.Widgets.NashmiAI.Controllers;

[Area(AreaNames.ADMIN)]
[AuthorizeAdmin]
[AutoValidateAntiforgeryToken]
[Route("Admin/NashmiAI/Configure")]
public sealed class NashmiAiController(ISettingService settings, IPluginService plugins,
    IProductRanker ranker, INotificationService notifications) : BasePluginController
{
    private const string ViewPath = "~/Plugins/Widgets.NashmiAI/Views/Configure.cshtml";

    [HttpGet]
    [CheckPermission(StandardPermission.Configuration.MANAGE_WIDGETS)]
    public async Task<IActionResult> Configure()
    {
        if (await plugins.GetPluginDescriptorBySystemNameAsync<NashmiAiPlugin>(NashmiAiPlugin.SystemName) == null)
            return NotFound();
        return View(ViewPath, await settings.LoadSettingAsync<NashmiAiSettings>());
    }

    [HttpPost]
    [CheckPermission(StandardPermission.Configuration.MANAGE_WIDGETS)]
    [RequestSizeLimit(4096)]
    public async Task<IActionResult> Configure(NashmiAiSettings configuration, CancellationToken cancellationToken)
    {
        if (await plugins.GetPluginDescriptorBySystemNameAsync<NashmiAiPlugin>(NashmiAiPlugin.SystemName) == null)
            return NotFound();

        var previous = await settings.LoadSettingAsync<NashmiAiSettings>();
        configuration.Model = configuration.Model?.Trim() ?? "";
        if (!OllamaProductRanker.IsAllowedModelName(configuration.Model))
            ModelState.AddModelError(nameof(configuration.Model), "Enter a local Ollama model tag, such as gemma3:4b.");
        else if (configuration.Enabled && (!previous.Enabled || configuration.Model != previous.Model) &&
            !await ranker.IsLocalModelAsync(configuration.Model, cancellationToken))
            ModelState.AddModelError(nameof(configuration.Model), "The model is unavailable in the local Ollama installation.");
        if (!ModelState.IsValid)
            return View(ViewPath, configuration);

        await settings.SaveSettingAsync(configuration);
        notifications.SuccessNotification("NASHMI AI settings saved.");
        return RedirectToAction(nameof(Configure));
    }
}
