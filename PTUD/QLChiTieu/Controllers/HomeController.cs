using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QLChiTieu.Data;
using QLChiTieu.Models;
using QLChiTieu.Models.ViewModels;

namespace QLChiTieu.Controllers;

public class HomeController : Controller
{
    private readonly AppDbContext _context;

    public HomeController(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index(int? month, int? year)
    {
        var now = DateTime.Today;
        var selectedMonth = month is >= 1 and <= 12 ? month.Value : now.Month;
        var selectedYear = year is >= 2000 and <= 2100 ? year.Value : now.Year;

        var dbYears = await _context.Transactions
            .Select(t => t.TransactionDate.Year)
            .Distinct()
            .ToListAsync();

        var availableYears = dbYears
            .Union(new[] { now.Year, selectedYear })
            .OrderByDescending(y => y)
            .ToList();

        var yearTransactions = await _context.Transactions
            .Where(t => t.TransactionDate.Year == selectedYear)
            .Select(t => new { t.TransactionDate, t.Type, t.Amount, t.Category })
            .ToListAsync();

        var monthTransactions = yearTransactions
            .Where(t => t.TransactionDate.Month == selectedMonth)
            .ToList();

        var totalIncome = monthTransactions
            .Where(t => t.Type == TransactionType.Income)
            .Sum(t => t.Amount);

        var totalExpense = monthTransactions
            .Where(t => t.Type == TransactionType.Expense)
            .Sum(t => t.Amount);

        var monthLabels = Enumerable.Range(1, 12)
            .Select(m => $"T{m}")
            .ToList();

        var monthlyIncomes = Enumerable.Range(1, 12)
            .Select(m => yearTransactions
                .Where(t => t.TransactionDate.Month == m && t.Type == TransactionType.Income)
                .Sum(t => t.Amount))
            .ToList();

        var monthlyExpenses = Enumerable.Range(1, 12)
            .Select(m => yearTransactions
                .Where(t => t.TransactionDate.Month == m && t.Type == TransactionType.Expense)
                .Sum(t => t.Amount))
            .ToList();

        var expenseByCategory = monthTransactions
            .Where(t => t.Type == TransactionType.Expense)
            .GroupBy(t => string.IsNullOrWhiteSpace(t.Category) ? "Chưa phân loại" : t.Category.Trim())
            .Select(g => new CategoryExpenseItem
            {
                Category = g.Key,
                Total = g.Sum(x => x.Amount)
            })
            .OrderByDescending(x => x.Total)
            .ToList();

        var model = new DashboardViewModel
        {
            SelectedMonth = selectedMonth,
            SelectedYear = selectedYear,
            AvailableYears = availableYears,
            TotalIncome = totalIncome,
            TotalExpense = totalExpense,
            TransactionCount = monthTransactions.Count,
            MonthLabels = monthLabels,
            MonthlyIncomes = monthlyIncomes,
            MonthlyExpenses = monthlyExpenses,
            ExpenseByCategory = expenseByCategory
        };

        return View(model);
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
