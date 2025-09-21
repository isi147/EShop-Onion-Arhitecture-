using EShop.Application.Repositories;
using EShop.Domain.Entities.Concretes;
using EShop.Infrastructure.Respositories;

namespace EShop.DataAccessLayer.Respositories;

public class ProductRepository : GenericRepository<Product>, IProductRepository
{
    public ProductRepository(EShopDbContext context) : base(context)
    {
    }

}
