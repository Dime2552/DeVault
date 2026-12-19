using DeVault.Application.Abstractions.Authentication;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace DeVault.WebAPI.Services
{
    internal sealed class CurrentUserService(IHttpContextAccessor httpContextAccessor) : ICurrentUserService
    {
        private ClaimsPrincipal? User => httpContextAccessor.HttpContext?.User;

        public bool IsAuthenticated => User?.Identity?.IsAuthenticated is true;
        public Guid? UserId
        {
            get
            {
                var sub = User?.FindFirstValue(JwtRegisteredClaimNames.Sub);
                return Guid.TryParse(sub, out var userId) ? userId : null;
            }
        }
    }
}
