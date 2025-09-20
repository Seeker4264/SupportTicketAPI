using Microsoft.EntityFrameworkCore;
using SupportTicketAPI.Data;
using SupportTicketAPI.Models.User;
using SupportTicketAPI.Utils;

namespace SupportTicketAPI.Controllers.UserController
{
    public static class UserController
    {
        /// <summary>
        /// Maps all of the endpoints for the User entity.
        /// </summary>
        /// <param name="app">
        /// RouteGroupBuilder to map the endpoints to.
        /// </param>
        public static void MapUserEndpoints(this RouteGroupBuilder app)
        {
            app.MapGet("/{id}", GetUser).RequireAuthorization();
            app.MapPost("/", CreateUser).RequireAuthorization();
            app.MapPut("/{id}", UpdateUser).RequireAuthorization();
            app.MapDelete("/{id}", DeleteUser).RequireAuthorization();

            app.MapPut("/role/{id}", UpdateUserRole).RequireAuthorization(param => param.RequireClaim("Role", "role:Admin"));
        }

        /// <summary>
        /// Get a specific user from the database by its UUID.
        /// </summary>
        /// <param name="id">
        /// The UUID of the user to retrieve.
        /// </param>
        /// <param name="db">
        /// Database from dependency injection.
        /// </param>
        /// <returns>
        /// The user if found, otherwise a 404 not found response.
        /// </returns>
        public static async Task<IResult> GetUser(Guid id, AppDbContext db)
        {
            var userFound = await db.User.FirstOrDefaultAsync(item => item.id == id);

            if (userFound != null)
            {
                var userEntity = new UserDTO(
                    id: userFound.id,
                    username: userFound.username,
                    email: userFound.email
                );

                return Results.Ok(userEntity);
            }
            return Results.NotFound();
        }

        /// <summary>
        /// Creates a new user in the database.
        /// </summary>
        /// <param name="newUser">
        /// The user to create as an object.
        /// </param>
        /// <param name="db">
        /// Database from dependency injection.
        /// </param>
        /// <returns>
        /// The created user.
        /// </returns>
        public static async Task<IResult> CreateUser(User newUser, AppDbContext db)
        {
            var passwordHashHandler = new PasswordHasher();
            var passwordHash = passwordHashHandler.HashPassword(newUser.password);

            var userExists = await db.User.AnyAsync(item => item.username == newUser.username || item.email == newUser.email);
            if (userExists) return Results.Conflict("User already exists");

            var userEntity = new User(
                id: Guid.NewGuid(),
                username: newUser.username,
                email: newUser.email,
                password: passwordHash,
                role: "User"
            );

            db.User.Add(userEntity);
            await db.SaveChangesAsync();

            return Results.Created($"/api/user/{userEntity.id}", userEntity);
        }

        /// <summary>
        /// Updates an existing user in the database.
        /// </summary>
        /// <param name="id">
        /// The UUID of the user to update.
        /// </param>
        /// <param name="newUser">
        /// The new user data to update the existing user with.
        /// </param>
        /// <param name="db">
        /// Database from dependency injection.
        /// </param>
        /// <returns>
        /// The user if updated, otherwise either a 404 not found response or a 400 bad request response.
        /// </returns>
        public static async Task<IResult> UpdateUser(Guid id, User newUser, AppDbContext db)
        {
            if (newUser.id != id) return Results.BadRequest();

            var user = await db.User.FirstOrDefaultAsync(item => item.id == id);

            if (user is null) return Results.NotFound();

            user.username = newUser.username;
            user.email = newUser.email;

            await db.SaveChangesAsync();

            var userEntity = new UserDTO(
                id: newUser.id,
                username: newUser.username,
                email: newUser.email
            );

            return Results.Ok(userEntity);
        }

        /// <summary>
        /// Updates an existing user role in the database.
        /// </summary>
        /// <param name="id">
        /// The UUID of the user to update.
        /// </param>
        /// <param name="newUser">
        /// The new user data to update the existing ticket with. Only the role field is used.
        /// </param>
        /// <param name="db">
        /// Database from dependency injection.
        /// </param>
        /// <returns>
        /// A success string if updated, otherwise either a 404 not found response or a 400 bad request response.
        /// </returns>
        public static async Task<IResult> UpdateUserRole(Guid id, User newUser, AppDbContext db)
        {
            if (newUser.role == "") return Results.BadRequest();

            var user = await db.User.FirstOrDefaultAsync(item => item.id == id);

            if (user is null) return Results.NotFound();

            var oldRole = user.role;
            user.role = newUser.role;

            await db.SaveChangesAsync();

            return Results.Ok($"User role successfully changed from {oldRole} to {newUser.role}");
        }

        /// <summary>
        /// Deletes a user with the specified UUID from the database.
        /// </summary>
        /// <param name="id">
        /// The UUID of the user to delete.
        /// </param>
        /// <param name="db">
        /// Database from dependency injection.
        /// </param>
        /// <returns>
        /// No content response if deleted, otherwise a 404 not found response.
        /// </returns>
        public static async Task<IResult> DeleteUser(Guid id, AppDbContext db)
        {
            var user = await db.User.FirstOrDefaultAsync(item => item.id == id);

            if (user is null) return Results.NotFound();

            db.User.Remove(user);
            await db.SaveChangesAsync();

            return Results.NoContent();
        }
    }
}
