using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Shopping.Data;
using Shopping.Models;

namespace Shopping.Controllers;

public sealed class OrdersController(ShoppingContext db) : Controller
{
    public async Task<IActionResult> Index(int? id)
    {
        var orders = await db.Orders.AsNoTracking()
            .Include(order => order.Customer)
            .Include(order => order.Supermarket)
            .OrderByDescending(order => order.OrderDate).ThenByDescending(order => order.Id)
            .ToListAsync();

        var selected = id.HasValue ? await WithDetails().SingleOrDefaultAsync(order => order.Id == id) : null;
        if (id.HasValue && selected is null)
            return NotFound();

        return View(new OrdersPage(orders, selected));
    }

    public async Task<IActionResult> Create()
    {
        var form = new OrderForm { OrderDate = DateTime.Now };
        await PopulateOptions(form);
        return View("Form", form);
    }

    [HttpPost]
    public Task<IActionResult> Create(OrderForm form) => Save(form, new Order());

    public async Task<IActionResult> Edit(int id)
    {
        var order = await db.Orders.AsNoTracking().Include(order => order.Details)
            .SingleOrDefaultAsync(order => order.Id == id);
        if (order is null)
            return NotFound();

        var form = new OrderForm
        {
            CustomerId = order.CustomerId,
            SupermarketId = order.SupermarketId,
            OrderDate = order.OrderDate,
            Quantities = order.Details.ToDictionary(line => line.ProductId, line => (decimal?)line.Quantity),
            Version = Convert.ToBase64String(order.Version)
        };
        ViewData["OrderId"] = id;
        await PopulateOptions(form, order);
        return View("Form", form);
    }

    [HttpPost]
    public async Task<IActionResult> Edit(int id, OrderForm form)
    {
        var order = await db.Orders.Include(order => order.Details).SingleOrDefaultAsync(order => order.Id == id);
        if (order is null)
            return NotFound();
        if (form.Version != Convert.ToBase64String(order.Version))
            return StaleOrder();

        ViewData["OrderId"] = id;
        return await Save(form, order);
    }

    public async Task<IActionResult> Delete(int id)
    {
        var order = await WithDetails().SingleOrDefaultAsync(order => order.Id == id);
        return order is null ? NotFound() : View(order);
    }

    [HttpPost, ActionName(nameof(Delete))]
    public async Task<IActionResult> DeleteConfirmed(int id, string? version)
    {
        var order = await db.Orders.FindAsync(id);
        if (order is null)
            return RedirectToAction(nameof(Index));
        if (version != Convert.ToBase64String(order.Version))
            return StaleOrder();

        db.Orders.Remove(order);
        try
        {
            await db.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            return StaleOrder();
        }

        return RedirectToAction(nameof(Index));
    }

    private async Task<IActionResult> Save(OrderForm form, Order order)
    {
        var quantities = form.Quantities.Where(item => item.Value.HasValue)
            .ToDictionary(item => item.Key, item => item.Value.GetValueOrDefault());

        if (quantities.Count == 0)
            ModelState.AddModelError(nameof(form.Quantities), "Вкажіть кількість хоча б одного продукту.");
        foreach (var (id, quantity) in quantities)
        {
            if (quantity < 0.001m || quantity > 999999.999m || decimal.Round(quantity, 3) != quantity)
                ModelState.AddModelError($"Quantities[{id}]", "Введіть кількість від 0.001 до 999999.999, до трьох десяткових знаків.");
        }

        if (form.CustomerId.HasValue && !await db.Customers.AnyAsync(customer => customer.Id == form.CustomerId))
            ModelState.AddModelError(nameof(form.CustomerId), "Виберіть наявного покупця.");
        if (form.SupermarketId.HasValue && !await db.Supermarkets.AnyAsync(store => store.Id == form.SupermarketId))
            ModelState.AddModelError(nameof(form.SupermarketId), "Виберіть наявний супермаркет.");

        var productIds = quantities.Keys.ToArray();
        var prices = await db.Products.Where(product => productIds.Contains(product.Id))
            .ToDictionaryAsync(product => product.Id, product => product.Price);
        if (prices.Count != quantities.Count)
            ModelState.AddModelError(nameof(form.Quantities), "Один із вибраних продуктів відсутній у каталозі.");

        if (ModelState.IsValid)
        {
            var newOrder = order.Id == 0;
            order.CustomerId = form.CustomerId!.Value;
            order.SupermarketId = form.SupermarketId!.Value;
            order.OrderDate = form.OrderDate!.Value;
            var existingLines = order.Details.ToDictionary(line => line.ProductId);

            foreach (var line in existingLines.Values.Where(line => !quantities.ContainsKey(line.ProductId)))
                db.OrderDetails.Remove(line);

            foreach (var (id, quantity) in quantities)
            {
                if (existingLines.TryGetValue(id, out var line))
                    line.Quantity = quantity;
                else
                    order.Details.Add(new OrderDetails { ProductId = id, Quantity = quantity, UnitPrice = prices[id] });
            }

            if (newOrder)
                db.Orders.Add(order);
            else
                // Check and advance the order's row version even when only its lines change.
                db.Entry(order).Property(item => item.OrderDate).IsModified = true;

            try
            {
                await db.SaveChangesAsync();
                return RedirectToAction(nameof(Index), null, new { id = order.Id }, "order-details");
            }
            catch (DbUpdateConcurrencyException)
            {
                return StaleOrder();
            }
            catch (DbUpdateException exception) when (!newOrder &&
                exception.InnerException is SqlException { Number: 2601 or 2627 })
            {
                return StaleOrder();
            }
            catch (DbUpdateException exception) when (exception.InnerException is SqlException { Number: 547 })
            {
                ModelState.AddModelError("", "Дані каталогу змінилися. Перевірте вибрані значення і спробуйте знову.");
            }
        }

        await PopulateOptions(form, order);
        return View("Form", form);
    }

    private IQueryable<Order> WithDetails() => db.Orders.AsNoTracking()
        .Include(order => order.Customer)
        .Include(order => order.Supermarket)
        .Include(order => order.Details).ThenInclude(line => line.Product);

    private async Task PopulateOptions(OrderForm form, Order? order = null)
    {
        var customers = await db.Customers.AsNoTracking().OrderBy(customer => customer.LastName)
            .ThenBy(customer => customer.FirstName).ThenBy(customer => customer.Id).ToListAsync();
        form.Customers = customers.Select(customer => new SelectListItem(
            $"{customer.FullName} ({customer.Address})", customer.Id.ToString())).ToArray();

        var stores = await db.Supermarkets.AsNoTracking().OrderBy(store => store.Name)
            .ThenBy(store => store.Address).ThenBy(store => store.Id).ToListAsync();
        form.Supermarkets = stores.Select(store => new SelectListItem(
            $"{store.Name} — {store.Address}", store.Id.ToString())).ToArray();

        var products = await db.Products.AsNoTracking().OrderBy(product => product.Name).ThenBy(product => product.Id)
            .Select(product => new OrderProductOption(product.Id, product.Name, product.Price)).ToListAsync();
        if (order is not null)
        {
            var savedPrices = order.Details.ToDictionary(line => line.ProductId, line => line.UnitPrice);
            products = products.Select(product => savedPrices.TryGetValue(product.Id, out var price)
                ? product with { Price = price }
                : product).ToList();
        }

        form.Products = products;
    }

    private IActionResult StaleOrder()
    {
        TempData["Notice"] = "Замовлення змінилося. Відкрийте його знову, щоб побачити актуальні дані.";
        return RedirectToAction(nameof(Index));
    }
}
