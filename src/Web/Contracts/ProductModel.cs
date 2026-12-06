using System.ComponentModel.DataAnnotations;

namespace Web.Contracts;

public sealed class ProductModel
{
    public string Id { get; set; } = string.Empty;

    [Required(ErrorMessage = "Артикул обов'язковий.")]
    public string Sku { get; set; } = string.Empty;

    [Required(ErrorMessage = "Назва обов'язкова.")]
    [StringLength(200, ErrorMessage = "Назва — максимум 200 символів.")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Одиниця виміру обов'язкова.")]
    [StringLength(20, ErrorMessage = "Одиниця виміру — максимум 20 символів.")]
    public string Unit { get; set; } = string.Empty;

    [Range(0, int.MaxValue, ErrorMessage = "Кількість не може бути від'ємною.")]
    public int Quantity { get; set; }
}
