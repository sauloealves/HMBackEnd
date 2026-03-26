using System.Security.Claims;
using HMAcademia.Application.DTOs;
using HMAcademia.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HMAcademia.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ReservasController : ControllerBase
{
    private readonly IReservaService _reservaService;

    public ReservasController(IReservaService reservaService)
    {
        _reservaService = reservaService;
    }

    [HttpGet("date/{date}")]
    public async Task<IActionResult> GetByDate(DateTime date)
    {
        var reservas = await _reservaService.GetReservasByDateAsync(date);
        return Ok(reservas);
    }

    [HttpGet("my")]
    public async Task<IActionResult> GetMyReservas()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (userId == null) return Unauthorized();

        var reservas = await _reservaService.GetMyReservasAsync(Guid.Parse(userId));
        return Ok(reservas);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateReservaDto request)
    {
        try
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null) return Unauthorized();

            var response = await _reservaService.CreateReservaAsync(request, Guid.Parse(userId));
            return Ok(response);
        }
        catch (Exception ex)
        {
            return BadRequest(new { Message = ex.Message });
        }
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Cancel(Guid id)
    {
        try
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null) return Unauthorized();

            await _reservaService.CancelReservaAsync(id, Guid.Parse(userId));
            return Ok();
        }
        catch (Exception ex)
        {
            return BadRequest(new { Message = ex.Message });
        }
    }
}
