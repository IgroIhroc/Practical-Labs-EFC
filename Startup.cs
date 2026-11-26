using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Shopping.Data;

namespace Shopping;

public sealed class Startup(IConfiguration configuration)
{
    public void ConfigureServices(IServiceCollection services)
    {
        services.AddControllersWithViews(options =>
            options.Filters.Add(new AutoValidateAntiforgeryTokenAttribute()));
        services.AddDbContext<ShoppingContext>(options => options.UseSqlServer(
            configuration.GetConnectionString("Shopping")
            ?? throw new InvalidOperationException("The Shopping connection string is missing.")));
    }
}
