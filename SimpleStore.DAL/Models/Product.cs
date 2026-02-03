using System.ComponentModel.DataAnnotations;

namespace SimpleStore.DAL.Models
{
    public class Product
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Name is required")]
        public string Name { get; set; }

        [Range(0.01, double.MaxValue, ErrorMessage = "Price must be positive")] 
        public decimal Price { get; set; }
        public int Quantity { get; set; }
        public string Category { get; set; }
        
    }
}

