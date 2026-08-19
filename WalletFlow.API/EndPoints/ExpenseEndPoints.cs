using Microsoft.EntityFrameworkCore;
using WalletFlow.API.Model;

namespace WalletFlow.API.EndPoints
{
    public static class ExpenseEndPoints
    {
        #region Public Methods
        public static void MapExpenseEndPoints(this WebApplication app)
        {
            app.MapGet("/api/expenses", GetExpenses);
            app.MapGet("/api/expenses/{id}", GetExpenseById);
            app.MapPost("/api/expenses", CreateExpense);
            app.MapPut("/api/expenses/{id}", UpdateExpense);
            app.MapDelete("/api/expenses/{id}", DeleteExpense);
        }

        #endregion

        #region Private Methods

        private static async Task<IResult> GetExpenses(AppDbContext db, int? idUser)
        {
            if (idUser is null)
            {
                return Results.BadRequest("idUser parameter is required.");
            }

            var userExists = await db.Users.AnyAsync(u => u.IdUser == idUser);

            if (!userExists)
            {
                return Results.NotFound("User not found.");
            }

            var expenses = await db.Expenses.Where(e => e.IdUser == idUser).ToListAsync();

            if(expenses is null)
            {
                return Results.BadRequest("No expenses found for the specified user.");
            }
            else
            {
                return Results.Ok(expenses);
            }
        }

        private static async Task<IResult> GetExpenseById(int id, AppDbContext db)
        {
            var expense = await db.Expenses.FindAsync(id);
            return expense is null ? Results.NotFound() : Results.Ok(expense);
        }

        private static async Task<IResult> CreateExpense(Expense expense, AppDbContext db)
        {
            db.Expenses.Add(expense);
            await db.SaveChangesAsync();
            return Results.Created($"/api/expenses/{expense.IdExpense}", expense);
        }

        private static async Task<IResult> UpdateExpense(Expense updatedExpense, AppDbContext db)
        {
            var expense = await db.Expenses.FindAsync(updatedExpense.IdExpense);
            if (expense is null) return Results.NotFound();
            expense.Amount = updatedExpense.Amount;
            expense.Description = updatedExpense.Description;
            expense.Date = updatedExpense.Date;
            await db.SaveChangesAsync();
            return Results.NoContent();
        }

        private static async Task<IResult> DeleteExpense(int id, AppDbContext db)
        {
            var expense = await db.Expenses.FindAsync(id);
            if (expense is null) return Results.NotFound();
            db.Expenses.Remove(expense);
            await db.SaveChangesAsync();
            return Results.NoContent();
        }

        #endregion
    }
}
