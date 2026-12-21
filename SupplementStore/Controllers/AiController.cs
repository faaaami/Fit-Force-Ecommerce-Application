using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using SupplementStore.Application.Interfaces.Services;

namespace SupplementStore.API.Controllers;

[ApiController]
[Authorize]
[EnableRateLimiting("ai")]
[Route("api/[controller]")]
public class AiController : ControllerBase
{
    private readonly IAiService _aiService;
    private readonly IKnowledgeService _knowledgeService;

    public AiController(
        IAiService aiService,
        IKnowledgeService knowledgeService)
    {
        _aiService = aiService;
        _knowledgeService = knowledgeService;
    }

    [HttpPost("ask")]
    public async Task<IActionResult> Ask([FromBody] AiRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Question))
        {
            return BadRequest(new
            {
                success = false,
                message = "Question is required."
            });
        }

        // Search SQL Server knowledge base
        var article = await _knowledgeService.SearchAsync(request.Question);

        // Send the retrieved context (if any) to Ollama
        var answer = await _aiService.AskAsync(
            request.Question,
            article?.Content
        );

        return Ok(new AiChatResponse
        {
            Success = true,
            Answer = answer
        });
    }
}

public class AiRequest
{
    public string Question { get; set; } = string.Empty;
}

public class AiChatResponse
{
    public bool Success { get; set; }

    public string Answer { get; set; } = string.Empty;
}