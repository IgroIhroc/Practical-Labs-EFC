using System.ComponentModel.DataAnnotations;

namespace Shopping.Models;

public sealed class Product : IValidatableObject
{
    public int Id { get; set; }

    [Display(Name = "Назва")]
    [Required(ErrorMessage = "Введіть назву продукту.")]
    [StringLength(50, ErrorMessage = "Дозволено до 50 символів.")]
    public string Name { get; set; } = "";

    [Display(Name = "Ціна, грн")]
    [Range(typeof(decimal), "0.01", "9999999.99", ErrorMessage = "Введіть ціну від 0.01 до 9999999.99.")]
    public decimal Price { get; set; }

    public ICollection<OrderDetails> OrderDetails { get; set; } = [];

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (decimal.Round(Price, 2) != Price)
            yield return new ValidationResult("Введіть ціну з точністю до двох десяткових знаків.", [nameof(Price)]);
    }
}
