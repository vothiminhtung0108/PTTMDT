using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QLChiTieu.Data;
using QLChiTieu.Models;

namespace QLChiTieu.Controllers;

public class TransactionsController : Controller
{
    private readonly AppDbContext _context;

    public TransactionsController(AppDbContext context)
    {
        _context = context;
    }

    private async Task LoadCategoriesAsync(string? currentCategory = null, TransactionType? currentType = null)
    {
        var activeCategories = await _context.Categories
            .Where(c => c.IsActive)
            .OrderByDescending(c => c.IsDefault)
            .ThenBy(c => c.Name)
            .ToListAsync();

        if (!string.IsNullOrWhiteSpace(currentCategory) && currentType.HasValue)
        {
            var alreadyIncluded = activeCategories.Any(c =>
                c.Type == currentType.Value &&
                string.Equals(c.Name, currentCategory.Trim(), StringComparison.OrdinalIgnoreCase));

            if (!alreadyIncluded)
            {
                activeCategories.Add(new Category
                {
                    Name = currentCategory.Trim(),
                    Type = currentType.Value,
                    IsActive = false
                });
            }
        }

        ViewBag.IncomeCategories = activeCategories
            .Where(c => c.Type == TransactionType.Income)
            .ToList();
        ViewBag.ExpenseCategories = activeCategories
            .Where(c => c.Type == TransactionType.Expense)
            .ToList();
    }

    // GET: Transactions
    public async Task<IActionResult> Index()
    {
        var transactions = await _context.Transactions
            .OrderByDescending(t => t.TransactionDate)
            .ThenByDescending(t => t.Id)
            .ToListAsync();

        var totalIncome = transactions
            .Where(t => t.Type == TransactionType.Income)
            .Sum(t => t.Amount);

        var totalExpense = transactions
            .Where(t => t.Type == TransactionType.Expense)
            .Sum(t => t.Amount);

        ViewBag.TotalIncome = totalIncome;
        ViewBag.TotalExpense = totalExpense;
        ViewBag.Balance = totalIncome - totalExpense;

        return View(transactions);
    }

    // GET: Transactions/Create
    public async Task<IActionResult> Create()
    {
        await LoadCategoriesAsync();
        return View(new Transaction { TransactionDate = DateTime.Today, Type = TransactionType.Expense });
    }

    // POST: Transactions/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Title,Amount,Type,Category,TransactionDate,Note")] Transaction transaction)
    {
        if (!Enum.IsDefined(typeof(TransactionType), transaction.Type))
        {
            ModelState.AddModelError(nameof(transaction.Type), "Loại giao dịch không hợp lệ.");
        }

        if (transaction.Amount <= 0)
        {
            ModelState.AddModelError(nameof(transaction.Amount), "Số tiền phải lớn hơn 0.");
        }

        if (!ModelState.IsValid)
        {
            await LoadCategoriesAsync(transaction.Category, transaction.Type);
            return View(transaction);
        }

        _context.Add(transaction);
        await _context.SaveChangesAsync();
        TempData["SuccessMessage"] = "Đã thêm giao dịch thành công.";
        return RedirectToAction(nameof(Index));
    }

    // GET: Transactions/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var transaction = await _context.Transactions.FindAsync(id);
        if (transaction == null)
        {
            return NotFound();
        }

        await LoadCategoriesAsync(transaction.Category, transaction.Type);
        return View(transaction);
    }

    // POST: Transactions/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("Id,Title,Amount,Type,Category,TransactionDate,Note")] Transaction transaction)
    {
        if (id != transaction.Id)
        {
            return NotFound();
        }

        if (!Enum.IsDefined(typeof(TransactionType), transaction.Type))
        {
            ModelState.AddModelError(nameof(transaction.Type), "Loại giao dịch không hợp lệ.");
        }

        if (transaction.Amount <= 0)
        {
            ModelState.AddModelError(nameof(transaction.Amount), "Số tiền phải lớn hơn 0.");
        }

        if (!ModelState.IsValid)
        {
            await LoadCategoriesAsync(transaction.Category, transaction.Type);
            return View(transaction);
        }

        try
        {
            _context.Update(transaction);
            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = "Đã cập nhật giao dịch thành công.";
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!await _context.Transactions.AnyAsync(t => t.Id == transaction.Id))
            {
                return NotFound();
            }
            throw;
        }

        return RedirectToAction(nameof(Index));
    }

    // GET: Transactions/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var transaction = await _context.Transactions
            .FirstOrDefaultAsync(t => t.Id == id);
        if (transaction == null)
        {
            return NotFound();
        }

        return View(transaction);
    }

    // POST: Transactions/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var transaction = await _context.Transactions.FindAsync(id);
        if (transaction != null)
        {
            _context.Transactions.Remove(transaction);
            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = "Đã xóa giao dịch thành công.";
        }

        return RedirectToAction(nameof(Index));
    }
}
