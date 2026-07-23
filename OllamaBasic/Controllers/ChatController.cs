using OllamaBasic.Models;
using OllamaBasic.Services;
using Microsoft.AspNetCore.Mvc;

namespace OllamaBasic.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ChatController : ControllerBase
{
    private readonly IChatService _chatService;

    public ChatController(IChatService chatService)
    {
        _chatService = chatService;
    }

    [HttpPost]
    public async Task<ActionResult<ChatResponse>> SendMessage(
        ChatRequest request,
        CancellationToken cancellationToken)
    {
        var response = await _chatService.SendMessageAsync(
            request.message,
            cancellationToken);

        return Ok(new ChatResponse
        {
            response = response
        });
    }
}