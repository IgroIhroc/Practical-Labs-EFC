using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Shopping.Data;
using Shopping.Models;

namespace Shopping.Controllers;

public sealed class SupermarketsController(ShoppingContext db) : Controller
{
    private const int PageSize = 3;

    public async Task<IActionResult> Index(int pageNumber = 1)
    {
        var query = db.Supermarkets.AsNoTracking();
        var totalPages = Math.Max(1, (int)Math.Ceiling(await query.CountAsync() / (double)PageSize));
        pageNumber = Math.Clamp(pageNumber, 1, totalPages);
        var supermarkets = await query.OrderBy(store => store.Name).ThenBy(store => store.Id)
            .Skip((pageNumber - 1) * PageSize).Take(PageSize).ToListAsync();
        return View(new SupermarketsPage(supermarkets, pageNumber, totalPages));
    }

    public async Task<IActionResult> Details(int id)
    {
        var supermarket = await db.Supermarkets.FindAsync(id);
        return supermarket is null ? NotFound() : View(supermarket);
    }

    public IActionResult Create() => View();

    [HttpPost]
    public async Task<IActionResult> Create([Bind("Name,Address")] Supermarket supermarket)
    {
        if (!ModelState.IsValid)
            return View(supermarket);

        db.Supermarkets.Add(supermarket);
        await db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var supermarket = await db.Supermarkets.FindAsync(id);
        return supermarket is null ? NotFound() : View(supermarket);
    }

    [HttpPost, ActionName(nameof(Edit))]
    public async Task<IActionResult> EditConfirmed(int id)
    {
        var supermarket = await db.Supermarkets.FindAsync(id);
        if (supermarket is null)
            return NotFound();

        if (!await TryUpdateModelAsync(supermarket, "", item => item.Name, item => item.Address))
            return View(supermarket);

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
        var supermarket = await db.Supermarkets.FindAsync(id);
        return supermarket is null ? NotFound() : View(supermarket);
    }

    [HttpPost, ActionName(nameof(Delete))]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var supermarket = await db.Supermarkets.FindAsync(id);
        if (supermarket is null)
            return RedirectToAction(nameof(Index));

        db.Supermarkets.Remove(supermarket);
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
            ModelState.AddModelError("", "Цей супермаркет є в замовленнях і не може бути видалений.");
            return View(supermarket);
        }

        return RedirectToAction(nameof(Index));
    }
}
