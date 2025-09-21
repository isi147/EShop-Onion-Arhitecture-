using EShop.Application.Repositories;
using EShop.Domain.Entities.Concretes;
using EShop.Infrastructure.Respositories;

namespace EShop.DataAccessLayer.Respositories;

public class CategoryRepository : GenericRepository<Category>, ICategoryRepository
{
    public CategoryRepository(EShopDbContext context) : base(context)
    {
    }
}
