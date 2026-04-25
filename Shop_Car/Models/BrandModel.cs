using System.ComponentModel.DataAnnotations;

namespace Shop_Car.Models
{
    public class BrandModel
    {
        [Key]
        public int Id { get; set; }

		[Required(ErrorMessage = "Hãy nhập tên thuơng hiệu")]
		public string Name { get; set; }

		[Required(ErrorMessage = "Hãy nhập mô tả thuơng hiệu")]
		public string Description { get; set; }
        public string Slug {  get; set; }
        public int Status { get; set; }

    }
}
