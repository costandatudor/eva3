using System.ComponentModel.DataAnnotations;
namespace DepozitApp.Models
{
    public class Product
    {
        
        public int Id { get; set; }
        
        [Required(ErrorMessage = "Name is required")]
        public string? Name { get; set; }
        [Required(ErrorMessage = "Category is required")]
        public string? Category { get; set; }
        [Required(ErrorMessage = "Price is required")]
        [Range(0.01,100000)]
        public double Price { get; set; }
        [Required(ErrorMessage = "Quantity is required")]
        [Range(0,1000)]
        public int Quantity { get; set; }
        [Display(Name = "Created At")]
        public DateTime CreatedAt { get; set; }
    }
}
