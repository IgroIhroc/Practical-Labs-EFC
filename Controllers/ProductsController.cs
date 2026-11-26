using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Shopping.Data;
using Shopping.Models;

namespace Shopping.Controllers;

public sealed class ProductsController(ShoppingContext db) : Controller
{
    public async Task<IActionResult> Index() => View(await db.Products.AsNoTracking()
        .OrderBy(product => product.Name).ThenBy(product => product.Id).ToListAsync());

    public async Task<IActionResult> Details(int id)
    {
        var product = await db.Products.FindAsync(id);
        return product is null ? NotFound() : View(product);
    }

    public IActionResult Create() => View();

    [HttpPost]
    public async Task<IActionResult> Create([Bind("Name,Price")] Product product)
    {
        if (!ModelState.IsValid)
            return View(product);

        db.Products.Add(product);
        await db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var product = await db.Products.FindAsync(id);
        return product is null ? NotFound() : View(product);
    }

    [HttpPost, ActionName(nameof(Edit))]
    public async Task<IActionResult> EditConfirmed(int id)
    {
        var product = await db.Products.FindAsync(id);
        if (product is null)
            return NotFound();

        if (!await TryUpdateModelAsync(product, "", item => item.Name, item => item.Price))
            return View(product);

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
        var product = await db.Products.FindAsync(id);
        return product is null ? NotFound() : View(product);
    }

    [HttpPost, ActionName(nameof(Delete))]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var product = await db.Products.FindAsync(id);
        if (product is null)
            return RedirectToAction(nameof(Index));

        db.Products.Remove(product);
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
            ModelState.AddModelError("", "Цей продукт є в замовленнях і не може бути видалений.");
            return View(product);
        }

        return RedirectToAction(nameof(Index));
    }
}
