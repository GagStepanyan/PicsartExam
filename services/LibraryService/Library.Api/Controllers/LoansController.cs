using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Library.Application.Services;
using Library.Application.DTOs;

namespace Library.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize] // all endpoints require user login
public class LoansController : ControllerBase
{
    private readonly LoanService _service;

    public LoansController(LoanService service)
    {
        _service = service;
    }

    private string? GetJwt()
        => Request.Headers.Authorization.ToString().Replace("Bearer ", "", StringComparison.OrdinalIgnoreCase);

    [HttpPost("borrow")]
    public async Task<IActionResult> Borrow([FromBody] BorrowBookRequest request, CancellationToken ct)
    {
        var jwt = GetJwt();
        if (string.IsNullOrWhiteSpace(jwt))
            return Unauthorized();

        var result = await _service.BorrowAsync(request, jwt, ct);

        return result.IsSuccess
            ? Ok(result.Value)
            : BadRequest(new { error = result.Error });
    }

    [HttpPost("return")]
    public async Task<IActionResult> Return([FromBody] ReturnBookRequest request, CancellationToken ct)
    {
        var jwt = GetJwt();
        if (string.IsNullOrWhiteSpace(jwt))
            return Unauthorized();

        var result = await _service.ReturnAsync(request, jwt, ct);

        return result.IsSuccess
            ? Ok(result.Value)
            : BadRequest(new { error = result.Error });
    }

    [HttpGet("me")]
    public async Task<IActionResult> GetMyLoans(CancellationToken ct)
    {
        var jwt = GetJwt();
        if (string.IsNullOrWhiteSpace(jwt))
            return Unauthorized();

        var result = await _service.GetMyLoansAsync(jwt, ct);

        return result.IsSuccess
            ? Ok(result.Value)
            : BadRequest(new { error = result.Error });
    }
}
