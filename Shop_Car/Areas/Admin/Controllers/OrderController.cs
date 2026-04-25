using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Shop_Car.Models;
using Shop_Car.Repository;

namespace Shop_Car.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class OrderController : Controller
	{
		
        private readonly DataContext _dataContext;
        public OrderController(DataContext datacontext)
        {
            _dataContext = datacontext;
        }

        public async Task<IActionResult> Index()
        {
            return View(await _dataContext.Orders.OrderByDescending(o => o.Id).ToListAsync());
        }

        public async Task<IActionResult> ViewOrder(string ordercode)
        {
            var DetailsOrder = await _dataContext.OrderDetails.Include(od => od.Product).Where(od => od.OrderCode==ordercode).ToListAsync();
            return View(DetailsOrder);
        }

		public async Task<IActionResult> Delete(int Id)
		{
			// Tìm order theo Id
			OrderModel order = await _dataContext.Orders.FindAsync(Id);

			// Kiểm tra xem order có tồn tại không
			if (order == null)
			{
				TempData["error"] = "Không tìm thấy đơn hàng để xóa.";
				return RedirectToAction("Index");
			}

			// Xóa order
			_dataContext.Orders.Remove(order);
			await _dataContext.SaveChangesAsync();

			TempData["success"] = "Đã xóa thành công";
			return RedirectToAction("Index");
		}
	}
}
