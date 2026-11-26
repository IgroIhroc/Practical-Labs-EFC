using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Shopping.Models;

public sealed class OrderForm
{
    [Display(Name = "Покупець")]
    [Required(ErrorMessage = "Виберіть покупця.")]
    public int? CustomerId { get; set; }

    [Display(Name = "Супермаркет")]
    [Required(ErrorMessage = "Виберіть супермаркет.")]
    public int? SupermarketId { get; set; }

    [Display(Name = "Дата й час замовлення")]
    [Required(ErrorMessage = "Вкажіть дату й час замовлення.")]
    public DateTime? OrderDate { get; set; }

    public Dictionary<int, decimal?> Quantities { get; set; } = [];
    public string? Version { get; set; }

    [BindNever]
    public IReadOnlyList<SelectListItem> Customers { get; set; } = [];

    [BindNever]
    public IReadOnlyList<SelectListItem> Supermarkets { get; set; } = [];

    [BindNever]
    public IReadOnlyList<OrderProductOption> Products { get; set; } = [];
}

public sealed record OrderProductOption(int Id, string Name, decimal Price);

public sealed record OrdersPage(IReadOnlyList<Order> Orders, Order? SelectedOrder);
