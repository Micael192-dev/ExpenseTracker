using System.Collections;
using System.Collections.ObjectModel;

namespace ExpenseTracker;

public partial class HistoryExpensesPage : ContentPage
{
	DatabaseService databaseService;
	ObservableCollection<Expense> ExpensesByCategory=new();
	List<Expense> listDatas;
	public HistoryExpensesPage(DatabaseService databaseService)
	{
		this.databaseService=databaseService;
		InitializeComponent();
		// connect the expenseByCategory with the ItemsSource of CollectionViewExpenseCards
		CollectionViewExpenseCards.ItemsSource=ExpensesByCategory;
	}

	private async void LoadHistoryExpensesWithOneCategory(string? categoryExpense)
	{
		// check if listDatas is null
		if (listDatas==null)
		{
			// if is null so get expenses from database
			listDatas=await databaseService.GetExpenses();
		}

		// clear the expenseByCategory, if he have same expenses
		if (ExpensesByCategory.Count > 0)
		{
			ExpensesByCategory.Clear();
		}

		// add expenses that whose category is equal the parameter categoryExpense
		foreach (Expense expense in listDatas)
		{
			if (expense.Category==categoryExpense)
			{
				ExpensesByCategory.Add(expense);
			}
		}
	}

    private void PickerCategoryExpenses_Focused(object sender, FocusEventArgs e)
	{
		// load the expenses in the CollectionViewExpenseCards with the category selected in the PickerCategoryExpenses
		string? categoryExpense=PickerCategoryExpenses.SelectedItem as string;
		LoadHistoryExpensesWithOneCategory(categoryExpense);
	}
}