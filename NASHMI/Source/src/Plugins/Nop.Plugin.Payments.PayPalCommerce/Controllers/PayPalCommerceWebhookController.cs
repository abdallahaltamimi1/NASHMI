using Microsoft.AspNetCore.Mvc;
using Nop.Plugin.Payments.PayPalCommerce.Services;

namespace Nop.Plugin.Payments.PayPalCommerce.Controllers;

public class PayPalCommerceWebhookController : Controller
{
    #region Fields

    private readonly PayPalCommerceServiceManager _serviceManager;
    private readonly PayPalCommerceSettings _settings;

    #endregion

    #region Ctor

    public PayPalCommerceWebhookController(PayPalCommerceServiceManager serviceManager,
        PayPalCommerceSettings settings)
    {
        _serviceManager = serviceManager;
        _settings = settings;
    }

    #endregion

    #region Methods

    [HttpPost]
    [RequestSizeLimit(64 * 1024)]
    public async Task<IActionResult> WebhookHandler()
    {
        if (!PayPalCommerceServiceManager.IsConnected(_settings))
            return NotFound();

        return await _serviceManager.HandleWebhookAsync(_settings, Request) ? Ok() : StatusCode(503);
    }

    #endregion
}
