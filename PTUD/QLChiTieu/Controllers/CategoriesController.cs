using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QLChiTieu.Data;
using QLChiTieu.Models;

namespace QLChiTieu.Controllers;

public class CategoriesController : Controller
{
    private readonly AppDbContext _context;

    public CategoriesController(AppDbContext context)
    {
        _context = context;
    }

    // GET: Categories
    public async Task<IActionResult> Index(TransactionType? type)
    {
        var query = _context.Categories.AsQueryable();

        if (type.HasValue && Enum.IsDefined(typeof(TransactionType), type.Value))
        {
            query = query.Where(c => c.Type == type.Value);
        }

        var categories = await query
            .OrderBy(c => c.Type)
            .ThenByDescending(c => c.IsActive)
            .ThenByDescending(c => c.IsDefault)
            .ThenBy(c => c.Name)
            .ToListAsync();

        var usageCounts = await _context.Transactions
            .Where(t => !string.IsNullOrEmpty(t.Category))
            .GroupBy(t => new { t.Type, Name = t.Category! })
            .Select(g => new { g.Key.Type, g.Key.Name, Count = g.Count() })
            .ToListAsync();

        var usageMap = usageCounts.ToDictionary(
            x => $"{x.Type}:{x.Name.Trim().ToLowerInvariant()}",
            x => x.Count);

        ViewBag.SelectedType = type;
        ViewBag.UsageMap = usageMap;

        return View(categories);
    }

    // GET: Categories/Create
    public IActionResult Create()
    {
        return View(new Category { IsActive = true, Type = TransactionType.Expense });
    }

    // POST: Categories/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Name,Type,Description,IsActive")] Category category)
    {
        category.Name = category.Name?.Trim() ?? string.Empty;
        category.Description = string.IsNullOrWhiteSpace(category.Description) ? null : category.Description.Trim();
        category.IsDefault = false;

        if (!Enum.IsDefined(typeof(TransactionType), category.Type))
        {
            ModelState.AddModelError(nameof(category.Type), "Loại danh mục không hợp lệ.");
        }

        bool exists = await _context.Categories.AnyAsync(c =>
            c.Type == category.Type && c.Name.ToLower() == category.Name.ToLower());
        if (exists)
        {
            ModelState.AddModelError(nameof(category.Name), "Danh mục này đã tồn tại trong cùng loại Thu/Chi.");
        }

        if (!ModelState.IsValid)
        {
            return View(category);
        }

        _context.Add(category);
        await _context.SaveChangesAsync();
        TempData["SuccessMessage"] = "Đã thêm danh mục mới thành công.";
        return RedirectToAction(nameof(Index));
    }

    // GET: Categories/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var category = await _context.Categories.FindAsync(id);
        if (category == null)
        {
            return NotFound();
        }

        return View(category);
    }

    // POST: Categories/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("Id,Name,Type,Description,IsDefault,IsActive")] Category category)
    {
        if (id != category.Id)
        {
            return NotFound();
        }

        category.Name = category.Name?.Trim() ?? string.Empty;
        category.Description = string.IsNullOrWhiteSpace(category.Description) ? null : category.Description.Trim();

        if (!Enum.IsDefined(typeof(TransactionType), category.Type))
        {
            ModelState.AddModelError(nameof(category.Type), "Loại danh mục không hợp lệ.");
        }

        bool duplicate = await _context.Categories.AnyAsync(c =>
            c.Id != category.Id &&
            c.Type == category.Type &&
            c.Name.ToLower() == category.Name.ToLower());
        if (duplicate)
        {
            ModelState.AddModelError(nameof(category.Name), "Danh mục này đã tồn tại trong cùng loại Thu/Chi.");
        }

        if (!ModelState.IsValid)
        {
            return View(category);
        }

        var existing = await _context.Categories.FindAsync(id);
        if (existing == null)
        {
            return NotFound();
        }

        existing.Name = category.Name;
        existing.Type = category.Type;
        existing.Description = category.Description;
        existing.IsActive = category.IsActive;

        await _context.SaveChangesAsync();
        TempData["SuccessMessage"] = "Đã cập nhật danh mục thành công.";
        return RedirectToAction(nameof(Index));
    }

    // POST: Categories/ToggleActive/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleActive(int id)
    {
        var category = await _context.Categories.FindAsync(id);
        if (category == null)
        {
            return NotFound();
        }

        category.IsActive = !category.IsActive;
        await _context.SaveChangesAsync();

        TempData["SuccessMessage"] = category.IsActive
            ? $"Đã kích hoạt lại danh mục \"{category.Name}\"."
            : $"Đã ngừng hoạt động danh mục \"{category.Name}\".";

        return RedirectToAction(nameof(Index));
    }

    // GET: Categories/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var category = await _context.Categories.FirstOrDefaultAsync(c => c.Id == id);
        if (category == null)
        {
            return NotFound();
        }

        var usageCount = await _context.Transactions.CountAsync(t =>
            t.Type == category.Type &&
            t.Category != null &&
            t.Category.ToLower() == category.Name.ToLower());

        ViewBag.UsageCount = usageCount;
        return View(category);
    }

    // POST: Categories/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var category = await _context.Categories.FindAsync(id);
        if (category == null)
        {
            return NotFound();
        }

        var isUsed = await _context.Transactions.AnyAsync(t =>
            t.Type == category.Type &&
            t.Category != null &&
            t.Category.ToLower() == category.Name.ToLower());

        if (isUsed)
        {
            TempData["ErrorMessage"] = $"Không thể xóa danh mục \"{category.Name}\" vì đang được giao dịch sử dụng. Hãy chọn Ngừng hoạt động thay thế.";
            return RedirectToAction(nameof(Index));
        }

        _context.Categories.Remove(category);
        await _context.SaveChangesAsync();
        TempData["SuccessMessage"] = $"Đã xóa danh mục \"{category.Name}\".";
        return RedirectToAction(nameof(Index));
    }
}
