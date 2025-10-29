using Azure.Core;
using BasicAuthentication.Data;
using Microsoft.AspNetCore.Authentication;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.Identity.Client;
using System.Net.Http.Headers;
using System.Security.Claims;
using System.Text;
using System.Text.Encodings.Web;

namespace BasicAuthentication.Models
{
    public class BasicAuthenticationHandler: AuthenticationHandler<AuthenticationSchemeOptions>
    {
        private readonly AppDbContext _context;
        public BasicAuthenticationHandler(IOptionsMonitor<AuthenticationSchemeOptions> options,ILoggerFactory logger,UrlEncoder encoder,AppDbContext context):base(options,logger, encoder)
        {
            _context = context;

        }
        // Core Method that performs authentication logic on each request
        // Called autometically when ASP.NET core needs to authenticate a request
        protected override async Task<AuthenticateResult> HandleAuthenticateAsync()
        {
            try
            {
                // step 1: Check if the Authentication header exists in the request.
                if (!Request.Headers.ContainsKey("Authorization"))
                {
                    return AuthenticateResult.Fail("Missing Authorization Header");
                }
                // step 2: Retrive the authorization header value
                var authorizationHeader = Request.Headers["Authorization"].ToString();

                // step 3: parse the heade to separate scheme and parameter
                if (!AuthenticationHeaderValue.TryParse(authorizationHeader, out var headerValue)){
                    return AuthenticateResult.Fail("Invalid Authorization Header");
                }
                // Step 4: Verify that the scheme is "Basic" (case-insensitive).
                if (!"Basic".Equals(headerValue.Scheme, StringComparison.OrdinalIgnoreCase))
                {
                    // If not Basic scheme, authentication is not applicable.
                    return AuthenticateResult.Fail("Invalid Authorization Scheme");
                }

                // Step 5: Decode the Base64-encoded credentials ("username:password").
                var credentialBytes = Convert.FromBase64String(headerValue.Parameter!);
                var credentials = Encoding.UTF8.GetString(credentialBytes).Split(':', 2);
                // Step 6: Validate that the decoded string contains exactly username and password.
                if (credentials.Length != 2)
                {
                    // If not, the credentials are invalid and authentication fails.
                    return AuthenticateResult.Fail("Invalid Authorization Header");
                }
                // Step 7: Extract username (here Email) and password from credentials.
                var email = credentials[0];
                var password = credentials[1];
                // Step 8: Query the database for the user by email.
                var user = await _context.Users.SingleOrDefaultAsync(u => u.Email == email);
                if (user == null || !PasswordHasher.VerifyPassword(user.PasswordHash, password))
                {
                    // User not found or password incorrect.
                    return AuthenticateResult.Fail("Invalid Username or Password");
                }
                // Step 9: Create claims that represent the user's identity and roles.
                var claims = new List<Claim>
                {
                    new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()), // Unique user ID
                    new Claim(ClaimTypes.Name, user.Email) // Username or email
                };
                // Step 10: Split roles by comma and add multiple claims
                var roles = user.Role.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
                // Add a claim for each role
                foreach (var role in roles)
                {
                    claims.Add(new Claim(ClaimTypes.Role, role));
                }
                // Step 11: Create a ClaimsIdentity with the authentication scheme name.
                var claimsIdentity = new ClaimsIdentity(claims, Scheme.Name);
                // Step 12: Create ClaimsPrincipal that holds the ClaimsIdentity (and potentially multiple identities).
                var claimsPrincipal = new ClaimsPrincipal(claimsIdentity);
                // Step 13: Create an AuthenticationTicket which encapsulates the user's identity (ClaimsPrincipal) and scheme info.
                // AuthenticationTicket is the object used by ASP.NET Core to store and
                // track the authenticated user’s ClaimsPrincipal during an authentication session.
                var authenticationTicket = new AuthenticationTicket(claimsPrincipal, Scheme.Name);
                // Step 14: Return success result with the AuthenticationTicket indicating successful authentication.
                return AuthenticateResult.Success(authenticationTicket);

            }
            catch (Exception)
            {

                throw;
            }
        }
    }
}