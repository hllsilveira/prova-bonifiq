using Microsoft.EntityFrameworkCore;
using ProvaPub.Models;
using ProvaPub.Repository;

namespace ProvaPub.Services
{

	public interface IProductService
	{
		public ProductList ListProducts(int page);
    }

	public class ProductService : IProductService
    {
		TestDbContext _ctx;

		public ProductService(TestDbContext ctx)
		{
			_ctx = ctx;
		}

		public ProductList  ListProducts(int page)
		{
			page = page <= 0 ? 0 : page;
            return new ProductList()
			{
				HasNext = false,
				TotalCount = 10,
				Products = _ctx.Products.
				OrderBy(x => x.Id).AsNoTracking().Skip(page).Take(10).ToList()
			};
		}

	}
}
