using Microsoft.AspNetCore.Identity;

namespace Shop_Car.Models
{
	public class AppUserModel : IdentityUser
	{
		public string Occupation {  get; set; }
	}
}
