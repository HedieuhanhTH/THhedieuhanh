using Microsoft.AspNetCore.Mvc;
using Shop_Car.Models;
using Shop_Car.Models.ViewModels;
using Shop_Car.Repository;

namespace Shop_Car.Controllers
{
	public class CartController : Controller
	{
		private readonly DataContext _dataContext;
		public CartController(DataContext _context)
		{
			_dataContext = _context;
		}
		public ActionResult Index()
		{
			List<CartModel> cartItems = HttpContext.Session.GetJson<List<CartModel>>("Cart") ?? new List<CartModel>();
			CartViewModel cartVm = new()
			{
				CartItems = cartItems,
				GrandTotal = cartItems.Sum(c => c.Quantity * c.Price)
			};
			return View(cartVm);
		}

		public async Task<IActionResult> Add(int Id)
		{
			ProductModel product = await _dataContext.Products.FindAsync(Id);
			List<CartModel> cart = HttpContext.Session.GetJson<List<CartModel>>("Cart") ?? new List<CartModel>();
			CartModel cartItems = cart.Where(x => x.ProductId == Id).FirstOrDefault();

			if (cartItems == null)
			{
				cart.Add(new CartModel(product));
			}
			else
			{
				cartItems.Quantity += 1;
			}
			HttpContext.Session.SetJson("Cart", cart);
			TempData["success"] = "Thêm sản phảm vào giỏ hàng thành công";
			return Redirect(Request.Headers["Referer"].ToString());
		}

		public async Task<IActionResult> Giam(int Id)
		{
			List<CartModel> cart = HttpContext.Session.GetJson<List<CartModel>>("Cart");
			CartModel cartItem = cart.Where(x => x.ProductId == Id).FirstOrDefault();
			if (cartItem.Quantity > 1)
			{
				--cartItem.Quantity;
			}
			else
			{
				cart.RemoveAll(p => p.ProductId == Id);
			}

			if (cart.Count == 0)
			{
				HttpContext.Session.Remove("Cart");
			}
			else
			{
				HttpContext.Session.SetJson("Cart", cart);
			}
            TempData["success"] = "Giảm số luọng sản phảm ở giỏ hàng thành công";
            return RedirectToAction("Index");
		}

		public async Task<IActionResult> Tang(int Id)
		{
			List<CartModel> cart = HttpContext.Session.GetJson<List<CartModel>>("Cart");
			CartModel cartItem = cart.Where(x => x.ProductId == Id).FirstOrDefault();

			if (cartItem.Quantity >= 1)
			{
				++cartItem.Quantity;
			}
			else
			{
				cart.RemoveAll(p => p.ProductId == Id);
			}

			if (cart.Count == 0)
			{
				HttpContext.Session.Remove("Cart");
			}
			else
			{
				HttpContext.Session.SetJson("Cart", cart);
			}
            TempData["success"] = "Tăng số luọng sản phảm vào giỏ hàng thành công";
            return RedirectToAction("Index");
		}

		public async Task<IActionResult> Xoa(int Id)
		{
			List<CartModel> cart = HttpContext.Session.GetJson<List<CartModel>>("Cart");
			cart.RemoveAll(p => p.ProductId == Id);
			if (cart.Count == 0)
			{
				HttpContext.Session.Remove("Cart");
			}
			else
			{
				HttpContext.Session.SetJson("Cart", cart);
			}
            TempData["success"] = "Xóa sản phảm trong giỏ hàng thành công";
            return RedirectToAction("Index");
		}
		public async Task<IActionResult> Clear()
		{
			HttpContext.Session.Remove("Cart");
            TempData["success"] = "Quét sạch giỏ hàng thành công";
            return RedirectToAction("Index");
		}
	}
}
