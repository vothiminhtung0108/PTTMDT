using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QLChiTieu.Models;

public enum TransactionType
{
    [Display(Name = "Thu nhập (Income)")]
    Income = 1,

    [Display(Name = "Chi tiêu (Expense)")]
    Expense = 2
}

public class Transaction
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Tiêu đề là bắt buộc.")]
    [StringLength(150, ErrorMessage = "Tiêu đề không được vượt quá 150 ký tự.")]
    [Display(Name = "Tiêu đề")]
    public string Title { get; set; } = string.Empty;

    [Required(ErrorMessage = "Số tiền là bắt buộc.")]
    [Range(0.01, double.MaxValue, ErrorMessage = "Số tiền phải lớn hơn 0.")]
    [Column(TypeName = "decimal(18,2)")]
    [Display(Name = "Số tiền")]
    public decimal Amount { get; set; }

    [Required(ErrorMessage = "Loại giao dịch là bắt buộc.")]
    [EnumDataType(typeof(TransactionType), ErrorMessage = "Loại giao dịch không hợp lệ.")]
    [Display(Name = "Loại giao dịch")]
    public TransactionType Type { get; set; } = TransactionType.Expense;

    [StringLength(100, ErrorMessage = "Danh mục không được vượt quá 100 ký tự.")]
    [Display(Name = "Danh mục")]
    public string? Category { get; set; }

    [Required(ErrorMessage = "Ngày giao dịch là bắt buộc.")]
    [DataType(DataType.Date)]
    [Display(Name = "Ngày giao dịch")]
    public DateTime TransactionDate { get; set; } = DateTime.Today;

    [StringLength(500, ErrorMessage = "Ghi chú không được vượt quá 500 ký tự.")]
    [Display(Name = "Ghi chú")]
    public string? Note { get; set; }
}
