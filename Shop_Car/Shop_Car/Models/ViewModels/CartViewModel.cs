namespace Shop_Car.Models.ViewModels
{
	public class CartViewModel
	{
		public List<CartModel> CartItems { get; set; }
		public decimal GrandTotal { get; set; }
	}
}
