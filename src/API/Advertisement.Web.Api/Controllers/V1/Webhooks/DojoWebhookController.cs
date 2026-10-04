using Advertisement.Application.Contracts.Services;
using Advertisement.Application.Features.Orders.Commands.UpdatePaymentIntentStatus;
using Advertisement.WebFramework.BaseController;
using Asp.Versioning;
using Mediator;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Advertisement.Web.Api.Controllers.V1.Webhooks;

[AllowAnonymous]
[ApiVersion("1")]
[ApiController]
[Route("api/v{version:apiVersion}/Webhooks/Dojo")]
public class DojoWebhookController(ISender sender) : BaseController
{
    [HttpPost]
    public async Task<IActionResult> Handle([FromBody] DojoWebhookPayloadDto payload)
    {
        var result = await sender.Send(new UpdateOrderPaymentIntentStatusCommand(payload.Data.PaymentIntentId));
        return base.OperationResult(result);
    }
}
