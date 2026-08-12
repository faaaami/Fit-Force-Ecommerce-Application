using Microsoft.AspNetCore.Mvc;
using SupplementStore.Application.Common.Responses;
using SupplementStore.Application.DTOs.ContactForm;
using SupplementStore.Application.Interfaces.Services;

namespace SupplementStore.API.Controllers;

[ApiController]
[Route("api/contact")]
public class ContactController : ControllerBase
{
    private readonly IContactService _service;

    public ContactController(
        IContactService service)
    {
        _service = service;
    }

    [HttpPost]
    public async Task<IActionResult> SendMessage(
        CreateContactMessageRequest request)
    {
        await _service.CreateAsync(request);

        return Ok(new ApiResponse<object>
        {
            Success = true,
            Message = "Message sent successfully",
            Data = null
        });
    }
}