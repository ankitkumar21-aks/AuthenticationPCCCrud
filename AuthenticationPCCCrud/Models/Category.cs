using AuthenticationPCCCrud.Models;
using System.ComponentModel.DataAnnotations;

namespace AuthenticationPCCCrud.Models
{
    public class Category
    {
        [Key]
        public int CategoryId { get; set; }

        [Required(ErrorMessage = "Category name is required")]
        [StringLength(100)]
        public string CategoryName { get; set; }

        [StringLength(500)]
        public string Description { get; set; }

        public bool Status { get; set; }

        public DateTime CreatedDate { get; set; }

        public ICollection<Course> Courses { get; set; }
            = new List<Course>();

        public ICollection<Product> Products { get; set; }
            = new List<Product>();
    }
}