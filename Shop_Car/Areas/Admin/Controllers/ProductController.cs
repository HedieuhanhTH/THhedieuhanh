using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Shop_Car.Models;
using Shop_Car.Repository;

namespace Shop_Car.Areas.Admin.Controllers
{
    [Area("Admin")]
	[Authorize]
	public class ProductController : Controller
	{
		
		private readonly DataContext _dataContext;
		private readonly IWebHostEnvironment _webHostEnvironment; // de upload file
		public ProductController(DataContext datacontext, IWebHostEnvironment webHostEnvironment)
		{
			_dataContext = datacontext;
			_webHostEnvironment = webHostEnvironment;
		}
		public async Task<IActionResult> Index()
		{
			return View(await _dataContext.Products.OrderByDescending(p => p.Id).Include(p => p.Category).Include(p => p.Brand).ToListAsync());
		}

	
		[HttpGet]
		public IActionResult Create()
		{
			ViewBag.Categories = new SelectList(_dataContext.Categories, "Id", "Name");
            ViewBag.Brands = new SelectList(_dataContext.Brands, "Id", "Name");
            return View();
		}

		
		[HttpPost]
		[ValidateAntiForgeryToken] 
		public async Task<IActionResult> Create(ProductModel product)
		{
            ViewBag.Categories = new SelectList(_dataContext.Categories, "Id", "Name" ,product.CategoryId);
            ViewBag.Brands = new SelectList(_dataContext.Brands, "Id", "Name", product.BrandId);

			if (ModelState.IsValid)
			{
				product.Slug = product.Name.Replace(" ", "-");// chuyen doi Ten cua Slug 'neu ma 'dau cach' thi se chuyen thanh dau '-'
				var slug = await _dataContext.Products.FirstOrDefaultAsync(p => p.Slug == product.Slug);
				if (slug != null)
				{
					ModelState.AddModelError("", "Sản phẩm đã tồn tại");
					return View(product);
				}
				
                if (product.ImageUpload != null)
					{
						string uploadDir = Path.Combine(_webHostEnvironment.WebRootPath, "media/products");
						string imageName = Guid.NewGuid().ToString() + "_" + product.ImageUpload.FileName; //random chuoi image cu thanh image moi de tranh trung 
						string filePath = Path.Combine(uploadDir, imageName);

						FileStream fs = new FileStream(filePath, FileMode.Create);
						await product.ImageUpload.CopyToAsync(fs); // copy image vao "media/products"
                        fs.Close();
						product.Image = imageName;
					}
				
				_dataContext.Add(product);
				await _dataContext.SaveChangesAsync();
				TempData["success"] = "Thêm sản phẩm thành công";
				return RedirectToAction("Index");
			}
			else
			{
				TempData["error"] = "Không ổn lỗi rồi (Models)"; 
				List<string> errors = new List<string>();
				foreach (var value in ModelState.Values)
				{
					foreach (var error in value.Errors)
					{
						errors.Add(error.ErrorMessage);
					}
				}
				string errorMessage = string.Join("/n", errors);
				return BadRequest(errorMessage);
			}
			return View(product);
        }

	
		public async Task<IActionResult> Edit (int Id)
		{
			ProductModel product = await _dataContext.Products.FindAsync(Id);
            ViewBag.Categories = new SelectList(_dataContext.Categories, "Id", "Name", product.CategoryId);
            ViewBag.Brands = new SelectList(_dataContext.Brands, "Id", "Name", product.BrandId);
            return View(product);
		}

		
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(ProductModel product)
        {
            ViewBag.Categories = new SelectList(_dataContext.Categories, "Id", "Name", product.CategoryId);
            ViewBag.Brands = new SelectList(_dataContext.Brands, "Id", "Name", product.BrandId);

			var existed_product = _dataContext.Products.Find(product.Id);

            if (ModelState.IsValid)
            {
                product.Slug = product.Name.Replace(" ", "-");// chuyen doi Ten cua Slug 'neu ma 'dau cach' thi se chuyen thanh dau '-'
                
                if (product.ImageUpload != null)
                {
					
					// lay anh
                    string uploadDir = Path.Combine(_webHostEnvironment.WebRootPath, "media/products");
                    string imageName = Guid.NewGuid().ToString() + "_" + product.ImageUpload.FileName; //random chuoi image cu thanh image moi de tranh trung 
                    string filePath = Path.Combine(uploadDir, imageName);

                    // xoa anh
                    string oldfilePath = Path.Combine(uploadDir, existed_product.Image);

                    try
                    {
                        if (System.IO.File.Exists(oldfilePath))
                        {
                            System.IO.File.Delete(oldfilePath);

                        }
                    }
                    catch (Exception ex)
                    {
                        ModelState.AddModelError("", "Xóa ảnh bị lỗi");
                    }

                    FileStream fs = new FileStream(filePath, FileMode.Create);
                    await product.ImageUpload.CopyToAsync(fs); // copy image vao "media/products"
                    fs.Close();
                    existed_product.Image = imageName;
     
                }

				existed_product.Name = product.Name;
				existed_product.Description = product.Description;
				existed_product.Price = product.Price;
				existed_product.CategoryId = product.CategoryId;
				existed_product.BrandId = product.BrandId;

                _dataContext.Update(existed_product);
                await _dataContext.SaveChangesAsync();
                TempData["success"] = "Sửa sản phẩm thành công";
                return RedirectToAction("Index");
            }
            else
            {
                TempData["error"] = "Không ổn lỗi rồi (Models)";
                List<string> errors = new List<string>();
                foreach (var value in ModelState.Values)
                {
                    foreach (var error in value.Errors)
                    {
                        errors.Add(error.ErrorMessage);
                    }
                }
                string errorMessage = string.Join("/n", errors);
                return BadRequest(errorMessage);
            }
            return View(product);
        }

		public async Task<IActionResult> Delete (int Id)
		{
            ProductModel product = await _dataContext.Products.FindAsync(Id);

			if (product == null)
			{
				return NotFound();
			}	
            string uploadDir = Path.Combine(_webHostEnvironment.WebRootPath, "media/products");
            string oldfilePath = Path.Combine(uploadDir, product.Image);

			try
			{
				if (System.IO.File.Exists(oldfilePath))
				{
					System.IO.File.Delete(oldfilePath);

                }
			}
			catch (Exception ex)
			{
				ModelState.AddModelError("", "Xóa ảnh bị lỗi");
			}
			_dataContext.Products.Remove(product);
			await _dataContext.SaveChangesAsync();
            TempData["error"] = "Đã xóa sản phẩm thành công";
			return RedirectToAction("Index");

        }
    }
}
