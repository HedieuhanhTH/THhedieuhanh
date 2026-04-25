using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Shop_Car.Repository;

namespace Shop_Car.Components
{
	public class CategoryViewComponent : ViewComponent
	{
		private readonly DataContext _dataContext;
		public CategoryViewComponent(DataContext context)
		{
			_dataContext = context;
		}
		public async Task<IViewComponentResult> InvokeAsync() => View(await _dataContext.Categories.ToListAsync());

	}
}
