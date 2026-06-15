using Lab10appsempr.Domain.Entities;
using Lab10_appsemprTicketera.Domain.Ports.IService;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Lab10_appsempr.Controller;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ResponseController : ControllerBase
{
    private readonly IResponseService _responseService;

    public ResponseController(IResponseService responseService)
    {
        _responseService = responseService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var responses = await _responseService.GetAllAsync();
        return Ok(responses);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var response = await _responseService.GetByIdAsync(id);
        return response is null ? NotFound() : Ok(response);
    }

    [HttpGet("ticket/{ticketId:guid}")]
    public async Task<IActionResult> GetByTicket(Guid ticketId)
    {
        var responses = await _responseService.GetByTicketIdAsync(ticketId);
        return Ok(responses);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] Response response)
    {
        response.ResponseId = Guid.NewGuid();
        await _responseService.AddAsync(response);
        return CreatedAtAction(nameof(GetById), new { id = response.ResponseId }, response);
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] Response response)
    {
        if (id != response.ResponseId) return BadRequest();
        await _responseService.UpdateAsync(response);
        return NoContent();
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        await _responseService.DeleteAsync(id);
        return NoContent();
    }
}

