using System.ComponentModel.DataAnnotations;

namespace Shopping.Models;

public sealed class Customer
{
    public int Id { get; set; }

    [Display(Name = "Ім’я")]
    [Required(ErrorMessage = "Введіть ім’я.")]
    [StringLength(50, ErrorMessage = "Дозволено до 50 символів.")]
    public string FirstName { get; set; } = "";

    [Display(Name = "Прізвище")]
    [Required(ErrorMessage = "Введіть прізвище.")]
    [StringLength(50, ErrorMessage = "Дозволено до 50 символів.")]
    public string LastName { get; set; } = "";

    [Display(Name = "Адреса")]
    [Required(ErrorMessage = "Введіть адресу.")]
    [StringLength(50, ErrorMessage = "Дозволено до 50 символів.")]
    public string Address { get; set; } = "";

    [Display(Name = "Знижка, %")]
    [Range(0, 100, ErrorMessage = "Введіть значення від 0 до 100.")]
    public int Discount { get; set; }

    public string FullName => $"{FirstName} {LastName}";

    public ICollection<Order> Orders { get; set; } = [];
}
