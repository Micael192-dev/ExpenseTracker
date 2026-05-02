using System.Collections;
using System.Collections.ObjectModel;

namespace ExpenseTracker;

public partial class HistoryExpensesPage : ContentPage
{
	DatabaseService databaseService;
	ObservableCollection<Expense> ExpensesCategory=new();
	List<Expense> listExpensesFromDatabase;
	double totalBalanceCategory;
	public HistoryExpensesPage(DatabaseService databaseService)
	{
		this.databaseService=databaseService;
		InitializeComponent();
		// connect the expenseByCategory with the ItemsSource of CollectionViewExpenseCards
		CollectionViewExpenseCards.ItemsSource=ExpensesCategory;
	}

	private async void LoadHistoryExpensesWithOneCategory(string? categoryExpense)
	{
		// reset the totalBalanceCategory to 0, for avoid one balance with value of many categories
		totalBalanceCategory=0;

		// check if listExpensesFromDatabase is null
		if (listExpensesFromDatabase==null)
		{
			// if is null so get expenses from database
			listExpensesFromDatabase=await databaseService.GetExpenses();
		}

		// clear the expenseCategory, if he have same expenses
		if (ExpensesCategory.Count > 0)
		{
			ExpensesCategory.Clear();
		}

		// add expenses whose category is equal the parameter categoryExpense and sum your amount in totalBalanceCategory
		foreach (Expense expense in listExpensesFromDatabase)
		{
			if (expense.Category==categoryExpense)
			{
				ExpensesCategory.Add(expense);
				totalBalanceCategory+=expense.Amount;
			}
		}
	}

    private void PickerCategoryExpenses_Focused(object sender, FocusEventArgs e)
	{
		// load the expenses in the CollectionViewExpenseCards with the category selected in the PickerCategoryExpenses
		string? categoryExpense=PickerCategoryExpenses.SelectedItem as string;
		LoadHistoryExpensesWithOneCategory(categoryExpense);

		// get the total balance of the category in LabelTotalBalanceCategory 
		GetTotalBalanceCategoryInLabel();
	}

	private void GetTotalBalanceCategoryInLabel()
	{
		LabelTotalBalanceCategory.Text=totalBalanceCategory.ToString();
	}

    private void ButtonDeleteExpense_Clicked(object sender, EventArgs e)
	{
		// put the expense to delete with BindingContext of the button clicked
		Button buttonDeleteExpense=sender as Button;
		Expense expenseDelete=buttonDeleteExpense.BindingContext as Expense;

		// delete the expense from database, from the ObservableCollection and from the listExpensesFromDatabase
		databaseService.DeleteExpense(expenseDelete);
		ExpensesCategory.Remove(expenseDelete);
		listExpensesFromDatabase.Remove(expenseDelete);

		// change the value of totaLBalanceCategory after delete the expense and get the new value
		totalBalanceCategory-=expenseDelete.Amount;
		GetTotalBalanceCategoryInLabel();
	}
    private async void EntryAmountExpense_Completed(object sender, EventArgs e)
	{
		// catch the expense with BindingContext of entryAmountExpense
		Entry entryAmountExpense=sender as Entry;
		Expense expenseBindingContext=entryAmountExpense.BindingContext as Expense;

		// check if newAmountExpense is one double valid
		bool newAmountExpenseIsValid=double.TryParse(entryAmountExpense.Text, out double newAmountExpense);
		if (newAmountExpenseIsValid)
		{
			// catch index of expense original in listExpenseFromDatabase
			int indexOriginalExpense=listExpensesFromDatabase.IndexOf(expenseBindingContext);

			// create copy of expenseBindingContext and put newAmountExpense in property Amount
			Expense newExpense=expenseBindingContext;
			newExpense.Amount=newAmountExpense;

			// remove old expence and insert the new version with amount update
			listExpensesFromDatabase.Remove(expenseBindingContext);
			listExpensesFromDatabase.Insert(indexOriginalExpense,newExpense);

			// update database with expense with new amount
			await databaseService.UpdateExpense(newExpense);

			// load historyExpense of category 
			LoadHistoryExpensesWithOneCategory(newExpense.Category);

			GetTotalBalanceCategoryInLabel();
		}
		else
		{
			entryAmountExpense.Text=expenseBindingContext.Amount.ToString();
		}
	}

}