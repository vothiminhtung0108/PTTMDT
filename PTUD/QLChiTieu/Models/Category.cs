using System.ComponentModel.DataAnnotations;

namespace QLChiTieu.Models;

public class Category
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Tên danh mục là bắt buộc.")]
    [StringLength(100, ErrorMessage = "Tên danh mục không được vượt quá 100 ký tự.")]
    [Display(Name = "Tên danh mục")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Loại danh mục là bắt buộc.")]
    [EnumDataType(typeof(TransactionType), ErrorMessage = "Loại danh mục không hợp lệ.")]
    [Display(Name = "Loại")]
    public TransactionType Type { get; set; } = TransactionType.Expense;

    [StringLength(250, ErrorMessage = "Mô tả không được vượt quá 250 ký tự.")]
    [Display(Name = "Mô tả")]
    public string? Description { get; set; }

    [Display(Name = "Mặc định")]
    public bool IsDefault { get; set; } = false;

    [Display(Name = "Đang hoạt động")]
    public bool IsActive { get; set; } = true;
}
