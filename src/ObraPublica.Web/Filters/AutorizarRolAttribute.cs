namespace ObraPublica.Web.Filters;

using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using ObraPublica.Web.Models.Enums;
using System.Security.Claims;

public class AutorizarRolAttribute : ActionFilterAttribute
{
    private readonly RolUsuario[] _rolesPermitidos;

    public AutorizarRolAttribute(params RolUsuario[] rolesPermitidos)
    {
        _rolesPermitidos = rolesPermitidos;
    }

    public override void OnActionExecuting(ActionExecutingContext contexto)
    {
        var rolClaim = contexto.HttpContext.User.FindFirst(ClaimTypes.Role)?.Value;

        if (rolClaim == null ||
            !Enum.TryParse<RolUsuario>(rolClaim, out var rolUsuario) ||
            !_rolesPermitidos.Contains(rolUsuario))
        {
            contexto.Result = new ForbidResult();
            return;
        }

        base.OnActionExecuting(contexto);
    }
}
