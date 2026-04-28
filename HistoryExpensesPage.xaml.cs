using System.Collections;

namespace ExpenseTracker;

public partial class HistoryExpensesPage : ContentPage
{
	DatabaseService databaseService;
	public HistoryExpensesPage(DatabaseService databaseService)
	{
		this.databaseService=databaseService;
		InitializeComponent();
		// insert the datas of database in one CollectionView
		LoadHistoryExpenses();
	}

	private async void LoadHistoryExpenses()
	{
		List<Expense> listDatas=await databaseService.GetExpenses();
		ExpenseCards.ItemsSource=listDatas;
	}
}