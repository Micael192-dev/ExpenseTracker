using System.Text;

namespace ExpenseTracker;
public partial class MainPage : ContentPage
{
	readonly DatabaseService databaseService;
	public MainPage(DatabaseService databaseService)
	{
		this.databaseService=databaseService;
		InitializeComponent();
		SetValueTextLabelNumberTotalBalance();
	}

	protected override void OnAppearing()
	{
		base.OnAppearing();
		// set the text of LabelNumberTotalBalance when user back to MainPage from HistoryExpensesPage
		SetValueTextLabelNumberTotalBalance();
	}

    private async void ButtonSave_Clicked(object sender, EventArgs e)
	{
		// create Instance of Expense
		Expense expense=new Expense();

		// catching item selected in PickerCategoryExpense and puting in description of expense
		expense.Category=PickerCategoryExpense.SelectedItem.ToString();
		expense.Description=EntryDescription.Text;

		// ckeck if value of EntryAmount.Text is valid double and put in Amount of expense if it`s valid
		bool resultIsDouble=double.TryParse(EntryAmount.Text, out double AmountInDouble);
		if (resultIsDouble)
		{
			expense.Amount=AmountInDouble;
		}

		// check if value of expense.Amount and expense.Category is valid
		if (resultIsDouble && expense.Category is not null)
		{
			// add expense in database 
			await databaseService.AddExpense(expense);
			
			// update the value of LabelNumberTotalBalance.Text
			double valueTotalBalanceUpdate=double.Parse(LabelNumberTotalBalance.Text)+double.Parse(EntryAmount.Text);
			LabelNumberTotalBalance.Text=valueTotalBalanceUpdate.ToString();
		}
	}

    private async void ButtonOpenHistoryExpenses_Clicked(object sender, EventArgs e)
	{
		// change page of MainPage to HistoryExpensesPage
		await Shell.Current.GoToAsync("HistoryExpensesPage");
	}

	private async void SetValueTextLabelNumberTotalBalance()
	{
		double value= await this.databaseService.CalculateTotalBalance();
		LabelNumberTotalBalance.Text=value.ToString();
	}

}
