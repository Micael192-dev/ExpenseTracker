
using SQLite;

namespace ExpenseTracker;
public class Expense
{
    [PrimaryKey, AutoIncrement]
    public int Id {get;set;}

    public string? Category {get;set;}
    public string? Description {get;set;}
    public double Amount {get;set;}
}