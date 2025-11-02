using Microsoft.AspNetCore.Mvc;
using Library.Application.Services;
using Library.Application.DTOs;
using Microsoft.AspNetCore.Authorization;

namespace Library.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BooksController : ControllerBase
{
    private readonly BookService _service;

    public BooksController(BookService service)
    {
        _service = service;
    }

    private string? GetJwt()
        => Request.Headers.Authorization.ToString().Replace("Bearer ", "", StringComparison.OrdinalIgnoreCase);

    // ✅ Public — anyone can see books
    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken ct)
    {
        var result = await _service.GetAllAsync(ct);
        return result.IsSuccess ? Ok(result.Value) : BadRequest(new { error = result.Error });
    }

    // ✅ Admin only — enforced by BookService using UsersService Role
    [Authorize] // we require authentication (role check happens inside service)
    [HttpPost]
    public async Task<IActionResult> Add([FromBody] AddBookRequest request, CancellationToken ct)
    {
        var jwt = GetJwt();
        if (string.IsNullOrWhiteSpace(jwt))
            return Unauthorized();

        var result = await _service.AddBookAsync(request, jwt, ct);
        return result.IsSuccess ? Ok(result.Value) : BadRequest(new { error = result.Error });
    }
}
