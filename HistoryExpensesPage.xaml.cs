using System.Collections;
using System.Collections.ObjectModel;

namespace ExpenseTracker;

public partial class HistoryExpensesPage : ContentPage
{
	DatabaseService databaseService;
	ObservableCollection<Expense> ExpensesByCategory=new();
	List<Expense> listDatas;
	double totalBalanceCategory;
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

		// add expenses whose category is equal the parameter categoryExpense and sum your amount in totalBalanceCategory
		foreach (Expense expense in listDatas)
		{
			if (expense.Category==categoryExpense)
			{
				ExpensesByCategory.Add(expense);
				totalBalanceCategory+=expense.Amount;
			}
		}
	}

    private void PickerCategoryExpenses_Focused(object sender, FocusEventArgs e)
	{
		// reset the totalBalanceCategory to 0, for avoid one balance with value of many categories
		totalBalanceCategory=0;

		// load the expenses in the CollectionViewExpenseCards with the category selected in the PickerCategoryExpenses
		string? categoryExpense=PickerCategoryExpenses.SelectedItem as string;
		LoadHistoryExpensesWithOneCategory(categoryExpense);

		// get the total balance of the category in LabelTotalBalanceCategory 
		GetTotalBalanceCategory();
	}

	private void GetTotalBalanceCategory()
	{
		LabelTotalBalanceCategory.Text=totalBalanceCategory.ToString();
	}
}