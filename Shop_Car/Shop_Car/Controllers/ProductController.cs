using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Shop_Car.Repository;

namespace Shop_Car.Controllers
{
    public class ProductController : Controller
    {
		private readonly DataContext _dataContext;
		public ProductController(DataContext context)
		{
			_dataContext = context;
		}
		public IActionResult Index()
		{
			var products = _dataContext.Products.Include("Category").Include("Brand").ToList();
			return View(products);
		}

		/*public async Task<IActionResult> ProductDetails(int Id)
		{
			*//*if (Id == null) return RedirectToAction("Index");*//*
			if (Id <= 0) return RedirectToAction("Index");
			var productsById = _dataContext.Products.Where(p => p.Id == Id).FirstOrDefault();
			if (productsById == null) return RedirectToAction("Index");
			return View(productsById);
		}*/
		public async Task<IActionResult> ProductDetails(int Id)
		{
			if (Id <= 0) return RedirectToAction("Index");

			var productsById = await _dataContext.Products
				.Include(p => p.Brand)    
				.Include(p => p.Category) 
				.FirstOrDefaultAsync(p => p.Id == Id);

			if (productsById == null)
				return RedirectToAction("Index");

			return View(productsById);
		}
	}
}
