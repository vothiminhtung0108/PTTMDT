using Microsoft.AspNetCore.Mvc;

namespace QLChiTieu.Controllers;

public class ModulesController : Controller
{
    public IActionResult Categories()
    {
        ViewData["Title"] = "Danh mục";
        ViewData["Description"] = "Quản lý danh mục thu nhập và chi tiêu (ví dụ: Lương, Ăn uống, Di chuyển, Nhà trọ).";
        return View("ComingSoon");
    }

    public IActionResult Budgets()
    {
        ViewData["Title"] = "Ngân sách";
        ViewData["Description"] = "Thiết lập hạn mức chi tiêu theo tháng và cảnh báo khi sắp vượt ngân sách.";
        return View("ComingSoon");
    }

    public IActionResult Reports()
    {
        ViewData["Title"] = "Báo cáo";
        ViewData["Description"] = "Xem và xuất báo cáo tổng hợp thu chi theo khoảng thời gian hoặc danh mục.";
        return View("ComingSoon");
    }

    public IActionResult Settings()
    {
        ViewData["Title"] = "Cài đặt";
        ViewData["Description"] = "Tùy chỉnh đơn vị tiền tệ, giao diện và các thiết lập cá nhân cho ứng dụng.";
        return View("ComingSoon");
    }
}
