using System.ComponentModel.DataAnnotations;

namespace Shop_Car.Models
{
	public class UserModel
	{
		public int Id { get; set; }
		[Required(ErrorMessage = "Hãy nhập tên đăng nhập")]
		public string UserName { get; set; }
		[Required(ErrorMessage = "Hãy nhập Email"),EmailAddress]
		public string Email { get; set; }
		[DataType(DataType.Password), Required(ErrorMessage = "Hãy nhập mật khẩu")]
		public string Password { get; set; }
	}
}
