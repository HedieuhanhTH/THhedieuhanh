using System.ComponentModel.DataAnnotations;
using System.Runtime.CompilerServices;

namespace Shop_Car.Models
{
    public class CategoryModel
    {
        [Key]
        public int Id { get; set; }

		[Required(ErrorMessage = "Hãy nhập tên danh mục")]
		public string Name { get; set; }
		[Required(ErrorMessage = "Hãy nhập mô tả danh mục")]
		public string Description { get; set; }
		
		public string Slug { get; set; }
        
        public int Status { get; set; }


    }
}
