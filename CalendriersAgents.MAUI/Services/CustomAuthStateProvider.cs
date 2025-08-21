using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.Maui.Storage;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text.Json;

namespace CalendriersAgents.MAUI.Services
{
    public class CustomAuthStateProvider : AuthenticationStateProvider
    {
        public override Task<AuthenticationState> GetAuthenticationStateAsync()
        {
            var token = Preferences.Get("authToken", null);

            if (string.IsNullOrWhiteSpace(token))
            {
                return Task.FromResult(new AuthenticationState(new ClaimsPrincipal(new ClaimsIdentity())));
            }

            var identity = new ClaimsIdentity(ParseClaimsFromJwt(token), "jwt");
            var user = new ClaimsPrincipal(identity);

            return Task.FromResult(new AuthenticationState(user));
        }

        public Task NotifyUserAuthentication(string token)
        {
            Preferences.Set("authToken", token);

            var identity = new ClaimsIdentity(ParseClaimsFromJwt(token), "jwt");
            var user = new ClaimsPrincipal(identity);

            NotifyAuthenticationStateChanged(Task.FromResult(new AuthenticationState(user)));
            return Task.CompletedTask;
        }

        public Task NotifyUserLogout()
        {
            Preferences.Remove("authToken");
            Preferences.Remove("authUser");

            NotifyAuthenticationStateChanged(Task.FromResult(new AuthenticationState(new ClaimsPrincipal(new ClaimsIdentity()))));
            return Task.CompletedTask;
        }

        public string ExtractUserRoleFromToken(string token)
        {
            var handler = new JwtSecurityTokenHandler();
            var jwt = handler.ReadJwtToken(token);
            return jwt.Claims.FirstOrDefault(c => c.Type == ClaimTypes.Role)?.Value ?? "";
        }

        public string ExtractClaimFromToken(string token, string claimType)
        {
            var handler = new JwtSecurityTokenHandler();
            var jwt = handler.ReadJwtToken(token);
            return jwt.Claims.FirstOrDefault(c => c.Type == claimType)?.Value ?? "";
        }

        private IEnumerable<Claim> ParseClaimsFromJwt(string jwt)
        {
            var claims = new List<Claim>();

            var payload = jwt.Split('.')[1];
            var jsonBytes = ParseBase64WithoutPadding(payload);
            var keyValuePairs = JsonSerializer.Deserialize<Dictionary<string, object>>(jsonBytes);

            if (keyValuePairs != null)
            {
                foreach (var kvp in keyValuePairs)
                {
                    var key = kvp.Key;
                    var value = kvp.Value?.ToString();

                    if (string.Equals(key, "role", StringComparison.OrdinalIgnoreCase))
                        claims.Add(new Claim(ClaimTypes.Role, value ?? ""));
                    else if (string.Equals(key, "sub", StringComparison.OrdinalIgnoreCase) ||
                             string.Equals(key, "name", StringComparison.OrdinalIgnoreCase))
                        claims.Add(new Claim(ClaimTypes.Name, value ?? ""));
                    else
                        claims.Add(new Claim(key, value ?? ""));
                }
            }

            foreach (var claim in claims)
                Console.WriteLine($"📌 Claim: {claim.Type} = {claim.Value}");

            return claims;
        }

        private static byte[] ParseBase64WithoutPadding(string base64)
        {
            switch (base64.Length % 4)
            {
                case 2: base64 += "=="; break;
                case 3: base64 += "="; break;
            }

            return Convert.FromBase64String(base64);
        }
    }
}
