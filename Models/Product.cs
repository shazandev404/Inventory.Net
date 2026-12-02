using System.ComponentModel.DataAnnotations;    

namespace InventoryApp.Models
{
    public class Product
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Product Name is required")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "SKU is required")]
        public string SKU { get; set; } = string.Empty;

        public string? Category { get; set; } = string.Empty;

        [Range(0, double.MaxValue, ErrorMessage = "Price must be a more than zero")]
        public double Price { get; set; }

        [Range(0, int.MaxValue, ErrorMessage = "Quantity must be a more than zero")]
        public int QuantityInStock { get; set; }

        [Range(0, int.MaxValue, ErrorMessage = "Reorder Level must be a more than zero")]
        public int ReorderLevel { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;


    }
}
