using System.ComponentModel.DataAnnotations;

namespace Shopping.Models;

public sealed class Supermarket
{
    public int Id { get; set; }

    [Display(Name = "Назва")]
    [Required(ErrorMessage = "Введіть назву супермаркету.")]
    [StringLength(50, ErrorMessage = "Дозволено до 50 символів.")]
    public string Name { get; set; } = "";

    [Display(Name = "Адреса")]
    [Required(ErrorMessage = "Введіть адресу.")]
    [StringLength(100, ErrorMessage = "Дозволено до 100 символів.")]
    public string Address { get; set; } = "";

    public ICollection<Order> Orders { get; set; } = [];
}
