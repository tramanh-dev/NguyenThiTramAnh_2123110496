using System.ComponentModel.DataAnnotations;

namespace NguyenThiTramAnh_2123110496.Models
{
    public class Category
    {
        [Key]
        public int CategoryId { get; set; }
        public string CategoryName { get; set; }

        public virtual ICollection<Product> Products { get; set; }
    }
}