using Microsoft.EntityFrameworkCore;
using Shop_Car.Models;

namespace Shop_Car.Repository
{
	public class SData
	{
		public static void SgData(DataContext _context)
		{
			_context.Database.Migrate();
			if (!_context.Products.Any())
			{
				CategoryModel camry = new CategoryModel { Name = "Camry", Slug = "camry", Description = "Camry cua Toyota", Status = 1 };
				CategoryModel m3 = new CategoryModel { Name = "M3", Slug = "m3", Description = "M3 cuaa BMW", Status = 1 };

				BrandModel toyota = new BrandModel {Name="Toyota", Slug="toyota", Description="Toyota cung tam tam",Status = 1};
				BrandModel bmw = new BrandModel { Name = "BMW", Slug = "bmw", Description = "BMW dat vai o", Status = 1 };

				_context.Products.AddRange(
					new ProductModel { Name = "Camry", Slug = "camry", Description = "Camrycamryy", Image = "camry.jpg", Category = camry, Brand = toyota, Price = 1000 },
					new ProductModel { Name = "M3", Slug = "m3", Description = "M3333333", Image = "m3.jpg", Category = m3, Brand = bmw, Price = 5000 }
				);
				_context.SaveChanges();

			}
		}
	}
}
