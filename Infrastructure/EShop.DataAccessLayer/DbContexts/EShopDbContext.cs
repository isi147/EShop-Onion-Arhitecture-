using EShop.Domain.Entities.Concretes;
using Microsoft.EntityFrameworkCore;

public class EShopDbContext:DbContext
{
    public EShopDbContext(DbContextOptions<EShopDbContext> options) : base(options)
    {

    }
    public DbSet<Category> Categories { get; set; }
    public DbSet<Product> Products { get; set; }


}
