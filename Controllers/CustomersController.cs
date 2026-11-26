using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Shopping.Data;
using Shopping.Models;

namespace Shopping.Controllers;

public sealed class CustomersController(ShoppingContext db) : Controller
{
    public async Task<IActionResult> Index(string? sort, string? search)
    {
        sort = sort is "last-desc" or "address" or "address-desc" ? sort : "last";
        search = search?.Trim() ?? "";
        var query = db.Customers.AsNoTracking();
        if (search.Length != 0)
        {
            var term = search.ToLowerInvariant();
            query = query.Where(customer => customer.LastName.ToLower().Contains(term)
                || customer.FirstName.ToLower().Contains(term));
        }

        var sorted = sort switch
        {
            "last-desc" => query.OrderByDescending(customer => customer.LastName),
            "address" => query.OrderBy(customer => customer.Address).ThenBy(customer => customer.LastName),
            "address-desc" => query.OrderByDescending(customer => customer.Address).ThenBy(customer => customer.LastName),
            _ => query.OrderBy(customer => customer.LastName)
        };

        var customers = await sorted.ThenBy(customer => customer.FirstName).ThenBy(customer => customer.Id).ToListAsync();
        return View(new CustomersPage(customers, sort, search));
    }

    public async Task<IActionResult> Details(int id)
    {
        var customer = await db.Customers.FindAsync(id);
        return customer is null ? NotFound() : View(customer);
    }

    public IActionResult Create() => View(new Customer());

    [HttpPost]
    public async Task<IActionResult> Create([Bind("FirstName,LastName,Address,Discount")] Customer customer)
    {
        if (!ModelState.IsValid)
            return View(customer);

        db.Customers.Add(customer);
        await db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var customer = await db.Customers.FindAsync(id);
        return customer is null ? NotFound() : View(customer);
    }

    [HttpPost, ActionName(nameof(Edit))]
    public async Task<IActionResult> EditConfirmed(int id)
    {
        var customer = await db.Customers.FindAsync(id);
        if (customer is null)
            return NotFound();

        if (!await TryUpdateModelAsync(customer, "", item => item.FirstName, item => item.LastName,
            item => item.Address, item => item.Discount))
            return View(customer);

        try
        {
            await db.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            return NotFound();
        }

        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int id)
    {
        var customer = await db.Customers.FindAsync(id);
        return customer is null ? NotFound() : View(customer);
    }

    [HttpPost, ActionName(nameof(Delete))]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var customer = await db.Customers.FindAsync(id);
        if (customer is null)
            return RedirectToAction(nameof(Index));

        db.Customers.Remove(customer);
        try
        {
            await db.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            return RedirectToAction(nameof(Index));
        }
        catch (DbUpdateException exception) when (exception.InnerException is SqlException { Number: 547 })
        {
            ModelState.AddModelError("", "У цього покупця є замовлення, тому його не можна видалити.");
            return View(customer);
        }

        return RedirectToAction(nameof(Index));
    }
}
