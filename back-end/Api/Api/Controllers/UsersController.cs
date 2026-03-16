using Application.UseCases.User.CreateUser;
using Application.UseCases.User.DeleteUser;
using Application.UseCases.User.GetUserById;
using Application.UseCases.User.GetUsers;
using Application.UseCases.User.UpdateUser;
using Asp.Versioning;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers.v1;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/[controller]")]
public class UsersController(IMediator mediator) : ControllerBase
{
    private readonly IMediator _mediator = mediator;

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateUserRequest request, CancellationToken ct)
    {
        var result = await _mediator.Send(request, ct);
        return StatusCode((int)result.StatusCode, result);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateUserRequest request, CancellationToken ct)
    {
        if (id != request.Id)
        {
            return BadRequest("Route id does not match request id.");
        }

        var result = await _mediator.Send(request, ct);
        return StatusCode((int)result.StatusCode, result);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        var result = await _mediator.Send(new DeleteUserRequest { IdUsuario = id }, ct);
        return StatusCode((int)result.StatusCode, result);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id, CancellationToken ct)
    {
        var result = await _mediator.Send(new GetUserByIdRequest { IdUsuario = id }, ct);
        return StatusCode((int)result.StatusCode, result);
    }

    [HttpGet]
    public async Task<IActionResult> GetPaged(
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 10,
        [FromQuery] string? name = null,
        [FromQuery] string? lastName = null,
        [FromQuery] string? email = null,
        [FromQuery] string? countryCode = null,
        [FromQuery] bool? wantsInformation = null,
        [FromQuery] bool includeDeleted = false,
        [FromQuery] string sortColumn = "CreatedAt",
        [FromQuery] string sortDirection = "DESC",
        CancellationToken ct = default)
    {
        var request = new GetUsersRequest
        {
            PageNumber = pageNumber,
            PageSize = pageSize,
            Name = name,
            LastName = lastName,
            Email = email,
            CountryCode = countryCode,
            WantsInformation = wantsInformation,
            IncludeDeleted = includeDeleted,
            SortColumn = sortColumn,
            SortDirection = sortDirection
        };

        var result = await _mediator.Send(request, ct);
        return StatusCode((int)result.StatusCode, result);
    }
}