namespace QLChiTieu.Models.ViewModels;

public class CategoryExpenseItem
{
    public string Category { get; set; } = string.Empty;
    public decimal Total { get; set; }
}

public class DashboardViewModel
{
    public int SelectedMonth { get; set; }
    public int SelectedYear { get; set; }
    public List<int> AvailableYears { get; set; } = new();

    public decimal TotalIncome { get; set; }
    public decimal TotalExpense { get; set; }
    public decimal Balance => TotalIncome - TotalExpense;
    public int TransactionCount { get; set; }

    public List<string> MonthLabels { get; set; } = new();
    public List<decimal> MonthlyIncomes { get; set; } = new();
    public List<decimal> MonthlyExpenses { get; set; } = new();

    public List<CategoryExpenseItem> ExpenseByCategory { get; set; } = new();

    public bool HasDataInSelectedMonth => TransactionCount > 0;
    public bool HasExpenseInSelectedMonth => ExpenseByCategory.Count > 0;
    public bool HasDataInSelectedYear => MonthlyIncomes.Any(x => x > 0) || MonthlyExpenses.Any(x => x > 0);
}
