using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using SupportTicketAPI.Data;
using SupportTicketAPI.Models.User;
using SupportTicketAPI.Utils;

namespace SupportTicketAPI.Controllers.AuthController
{
    public static class AuthController
    {
        /// <summary>
        /// Maps all of the endpoints for the Auth entity.
        /// </summary>
        /// <param name="app">
        /// RouteGroupBuilder to map the endpoints to.
        /// </param>
        public static void MapAuthEndpoints(this RouteGroupBuilder app)
        {
            app.MapGet("/login", Login);
            app.MapPost("/register", Register);
        }

        /// <summary>
        /// Logs the user in and returns a JWT token if successful.
        /// </summary>
        /// <param name="loginCredentials">
        /// The login credentials as an object. Fields: username, password.
        /// </param>
        /// <param name="db">
        /// Database from dependency injection.
        /// </param>
        /// <param name="config">
        /// Used to get the secret key for JWT token generation.
        /// </param>
        /// <returns>
        /// The JWT token if login is successful, otherwise either a 404 not found response or a 400 bad request response if passwords do not match.
        /// </returns>
        public static async Task<IResult> Login([FromBody] UserAuth loginCredentials, AppDbContext db, IConfiguration config)
        {
            string? secretKey = config.GetValue<string>("SecretKeyJwt");
            if (secretKey == null) return Results.InternalServerError("There was an issue on our end");
            var passwordHashHandler = new PasswordHasher();

            var user = await db.User.FirstOrDefaultAsync(item => item.username == loginCredentials.username);
            if (user is null) return Results.NotFound("User not found");

            var passwordValid = passwordHashHandler.VerifyPassword(loginCredentials.password, user.password);
            if (!passwordValid) return Results.Unauthorized();

            var tokenHandler = new JwtSecurityTokenHandler();
            var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey));
            var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256Signature);

            var tokenDescription = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(new Claim[]
                {
                    new Claim(ClaimTypes.Name, user.username),
                    new Claim("Role", $"role:{user.role}"),
                }),
                Expires = DateTime.UtcNow.AddMonths(1),
                SigningCredentials = credentials,
            };

            var token = tokenHandler.CreateToken(tokenDescription);
            return Results.Ok(tokenHandler.WriteToken(token));
        }

        /// <summary>
        /// Registers a new user in the database.
        /// </summary>
        /// <param name="registerCredentials">
        /// The registration credentials as an object. Fields: username, email, password.
        /// </param>
        /// <param name="db">
        /// Database from dependency injection.
        /// </param>
        /// <returns>
        /// The created user if successful, otherwise a 409 conflict response if the user already exists.
        /// </returns>
        public static async Task<IResult> Register([FromBody] User registerCredentials, AppDbContext db)
        {
            var passwordHashHandler = new PasswordHasher();

            var userExists = await db.User.AnyAsync(item => item.username == registerCredentials.username || item.email == registerCredentials.email);
            if (userExists) return Results.Conflict("User already exists");

            var hashedPassword = passwordHashHandler.HashPassword(registerCredentials.password);

            var userEntity = new User(
                id: Guid.NewGuid(),
                username: registerCredentials.username,
                email: registerCredentials.email,
                password: hashedPassword,
                role: "User"
            );

            db.User.Add(userEntity);
            await db.SaveChangesAsync();

            return Results.Created($"/api/user/{userEntity.id}", userEntity);
        }
    }
}
