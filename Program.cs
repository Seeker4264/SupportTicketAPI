using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using SupportTicketAPI.Data;
using SupportTicketAPI.Controllers.TicketController;
using SupportTicketAPI.Controllers.AuthController;
using SupportTicketAPI.Controllers.UserController;

/// The starting point of the application.
/// Application builder and configuration happens here.

var builder = WebApplication.CreateBuilder(args);

string? secretKey = builder.Configuration.GetValue<string>("SecretKeyJwt");
if (secretKey == null) throw new Exception("Secret Error: 'SecretKeyJwt' not found in configuration");

builder.Services.AddAuthorization();
builder.Services.AddAuthentication("Bearer").AddJwtBearer(options =>
{
    var signingKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey));

    var signingCredentials = new SigningCredentials(signingKey, SecurityAlgorithms.HmacSha256Signature);

    options.RequireHttpsMetadata = false;
    options.TokenValidationParameters = new TokenValidationParameters()
    {
        ValidateAudience = false,
        ValidateIssuer = false,
        IssuerSigningKey = signingKey,
    };
});
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection"))
);

/// App build execution.
/// The app is built and the routes are mapped to their respective controllers.

var app = builder.Build();

var authRoute = app.MapGroup("/auth");
authRoute.MapAuthEndpoints();

var ticketRoute = app.MapGroup("/api/ticket");
ticketRoute.MapTicketEndpoints();

var userRoute = app.MapGroup("/api/user");
userRoute.MapUserEndpoints();

app.Run();
