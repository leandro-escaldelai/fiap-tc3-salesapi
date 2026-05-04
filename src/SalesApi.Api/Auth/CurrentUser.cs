using System.Security.Claims;
using SalesApi.Application.Exceptions;

namespace SalesApi.Api.Auth;

public static class CurrentUser
{
    public static Guid Id(ClaimsPrincipal user)
    {
        var sub = user.FindFirst("sub")?.Value
                  ?? user.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (!Guid.TryParse(sub, out var id))
            throw new ForbiddenException("Token inválido.");
        return id;
    }
}
