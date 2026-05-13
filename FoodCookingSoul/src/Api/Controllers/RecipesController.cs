using FoodCookingSoul.Application.Analysis;
using FoodCookingSoul.Application.Conversations;
using FoodCookingSoul.Application.Recipes;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FoodCookingSoul.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class RecipesController(IMediator mediator) : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> Submit([FromBody] SubmitRecipeCommand command, CancellationToken ct)
    {
        var id = await mediator.Send(command, ct);
        return CreatedAtAction(nameof(Analyze), new { id }, new { id });
    }

    [HttpPost("{id:guid}/analyze")]
    public async Task<IActionResult> Analyze(Guid id, CancellationToken ct)
    {
        var score = await mediator.Send(new AnalyzeRecipeCommand(id), ct);
        return Ok(score);
    }

    [HttpPost("{id:guid}/conversation")]
    public async Task<IActionResult> Conversation(Guid id, [FromBody] ConversationRequest request, CancellationToken ct)
    {
        var chefId = Guid.Parse(User.FindFirst("sub")!.Value);
        var response = await mediator.Send(new ContinueConversationCommand(id, chefId, request.Message), ct);
        return Ok(response);
    }
}

public record ConversationRequest(string? Message);
