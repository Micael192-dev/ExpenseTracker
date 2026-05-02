using SQLite;

namespace ExpenseTracker;

public class DatabaseService
{
    SQLiteAsyncConnection? _database;

    async Task Init()
    {
        if (_database is not null)
        {
            return;
        }

        // Path of database: Local folder + filename
        var databasePath = Path.Combine(FileSystem.AppDataDirectory, "DatabaseApp.db3");

        _database = new SQLiteAsyncConnection(databasePath);
        // Create the table if it doesn't exist
        await _database.CreateTableAsync<Expense>();
    }

    public async Task AddExpense(Expense expense)
    {
        await Init();
        await _database!.InsertAsync(expense);
    }

    public async Task DeleteExpense(Expense expense)
    {
        await Init();
        await _database!.DeleteAsync(expense);
    }

    public async Task UpdateExpense(Expense expense)
    {
        await Init();
        await _database!.UpdateAsync(expense);
    }

    public async Task<List<Expense>> GetExpenses()
    {
        await Init();
        return await _database!.Table<Expense>().ToListAsync();
    }

    public async Task<double> CalculateTotalBalance()
    {
        List<Expense> expensesDatabase = await GetExpenses();
        double valueTotalBalance=0;

        foreach (Expense expense in expensesDatabase)
        {
            valueTotalBalance+=expense.Amount;
        }

        return valueTotalBalance;
    }
}