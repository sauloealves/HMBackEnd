using HMAcademia.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HMAcademia.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class QuadrasController : ControllerBase
{
    private readonly IQuadraService _quadraService;

    public QuadrasController(IQuadraService quadraService)
    {
        _quadraService = quadraService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var quadras = await _quadraService.GetAllAsync();
        return Ok(quadras);
    }
}
