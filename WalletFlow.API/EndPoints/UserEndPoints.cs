using Microsoft.EntityFrameworkCore;
using WalletFlow.API.Model;

namespace WalletFlow.API.EndPoints
{
    public static class UserEndPoints
    {
        #region Public Methods

        public static void MapUserEndPoints(this WebApplication app)
        {
            app.MapGet("/api/users", GetUsers);
            app.MapGet("/api/users/{id}", GetUserById);
            app.MapPost("/api/users/login", LoginUser);
            app.MapPost("/api/users", CreateUser);
            app.MapPut("/api/users/{id}", UpdateUser);
            app.MapDelete("/api/users/{id}", DeleteUser);
        }

        #endregion

        #region Private Methods

        private static async Task<IResult> GetUsers(AppDbContext db)
        {
            var users = await db.Users.ToListAsync();
            return Results.Ok(users);
        }

        private static async Task<IResult> GetUserById(int id, AppDbContext db)
        {
            var user = await db.Users.FindAsync(id);
            return user is null ? Results.NotFound() : Results.Ok(user);
        }

        private static async Task<IResult> LoginUser(UserLogin user, AppDbContext db)
        {
            var existingUser = await db.Users.FirstOrDefaultAsync(u => u.UserName == user.Email && u.Password == user.Password);
            return existingUser is null ? Results.NotFound() : Results.Ok(existingUser);
        }

        private static async Task<IResult> CreateUser(User user, AppDbContext db)
        {
            db.Users.Add(user);
            await db.SaveChangesAsync();
            return Results.Created($"/api/users/{user.IdUser}", user);
        }

        private static async Task<IResult> UpdateUser(int id, User user, AppDbContext db)
        {
            var existingUser = await db.Users.FindAsync(id);
            if (existingUser is null) return Results.NotFound();
            existingUser.UserName = user.UserName;
            existingUser.Password = user.Password;
            await db.SaveChangesAsync();
            return Results.NoContent();
        }

        private static async Task<IResult> DeleteUser(int id, AppDbContext db)
        {
            var existingUser = await db.Users.FindAsync(id);
            if (existingUser is null) return Results.NotFound();
            db.Users.Remove(existingUser);
            await db.SaveChangesAsync();
            return Results.NoContent();
        }

        #endregion

    }
}
