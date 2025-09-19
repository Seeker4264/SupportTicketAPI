using Microsoft.EntityFrameworkCore;
using SupportTicketAPI.Data;
using SupportTicketAPI.Models.Ticket;

namespace SupportTicketAPI.Controllers.TicketController
{
    public static class TicketController
    {
        /// <summary>
        /// Maps all of the endpoints for the Ticket entity.
        /// </summary>
        /// <param name="app">
        /// RouteGroupBuilder to map the endpoints to.
        /// </param>
        public static void MapTicketEndpoints(this RouteGroupBuilder app)
        {
            app.MapGet("/", GetAllTickets).RequireAuthorization(param => param.RequireClaim("Role", "role:Admin"));
            app.MapGet("/{id}", GetTicket).RequireAuthorization();
            app.MapPost("/", CreateTicket).RequireAuthorization();
            app.MapPut("/{id}", UpdateTicket).RequireAuthorization();
            app.MapDelete("/{id}", DeleteTicket).RequireAuthorization(param => param.RequireClaim("Role", "role:Admin"));
        }

        /// <summary>
        /// Get all tickets from the database.
        /// </summary>
        /// <param name="db">
        /// Database from dependency injection.
        /// </param>
        /// <returns>
        /// List of all tickets in the database.
        /// </returns>
        public static async Task<List<Ticket>> GetAllTickets(AppDbContext db)
        {
            return await db.Ticket.ToListAsync();
        }

        /// <summary>
        /// Get a single ticket from the database by its ID.
        /// </summary>
        /// <param name="id">
        /// The ID of the ticket to retrieve.
        /// </param>
        /// <param name="db">
        /// Database from dependency injection.
        /// </param>
        /// <returns>
        /// A ticket if found, otherwise a 404 not found response.
        /// </returns>
        public static async Task<IResult> GetTicket(int id, AppDbContext db)
        {
            return await db.Ticket.FirstOrDefaultAsync(item => item.id == id)
                is Ticket item
                ? Results.Ok(item)
                : Results.NotFound();
        }

        /// <summary>
        /// Creates a new ticket in the database.
        /// </summary>
        /// <param name="newTicket">
        /// The ticket to create as an object.
        /// </param>
        /// <param name="db">
        /// Database from dependency injection.
        /// </param>
        /// <returns>
        /// The created ticket.
        /// </returns>
        public static async Task<IResult> CreateTicket(Ticket newTicket, AppDbContext db)
        {
            db.Ticket.Add(newTicket);
            await db.SaveChangesAsync();

            return Results.Created($"/api/ticket/{newTicket.id}", newTicket);
        }

        /// <summary>
        /// Updates an existing ticket in the database.
        /// </summary>
        /// <param name="id">
        /// The ID of the ticket to update.
        /// </param>
        /// <param name="newTicket">
        /// The new ticket data to update the existing ticket with.
        /// </param>
        /// <param name="db">
        /// Database from dependency injection.
        /// </param>
        /// <returns>
        /// The ticket if updated, otherwise either a 404 not found response or a 400 bad request response.
        /// </returns>
        public static async Task<IResult> UpdateTicket(int id, Ticket newTicket, AppDbContext db)
        {
            if(newTicket.id != id) return Results.BadRequest();

            var ticket = await db.Ticket.FirstOrDefaultAsync(item => item.id == id);

            if(ticket is null) return Results.NotFound();

            ticket.username = newTicket.username;
            ticket.description = newTicket.description;
            ticket.type = newTicket.type;

            await db.SaveChangesAsync();

            return Results.Ok(ticket);
        }

        /// <summary>
        /// Deletes a ticket with the specified identifier from the database.
        /// </summary>
        /// <param name="id">
        /// The ID of the ticket to delete.
        /// </param>
        /// <param name="db">
        /// Database from dependency injection.
        /// </param>
        /// <returns>
        /// No content response if deleted, otherwise a 404 not found response.
        /// </returns>
        public static async Task<IResult> DeleteTicket(int id, AppDbContext db)
        {
            var ticket = await db.Ticket.FirstOrDefaultAsync(item => item.id == id);

            if (ticket is null) return Results.NotFound();

            db.Ticket.Remove(ticket);
            await db.SaveChangesAsync();

            return Results.NoContent();
        }
    }
}
