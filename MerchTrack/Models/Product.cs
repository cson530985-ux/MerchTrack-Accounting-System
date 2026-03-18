using System.ComponentModel.DataAnnotations;

namespace MerchTrack.Models
{
    public class Product
    {
        [Key]
        public int ProductId { get; set; }

        [Required]
        [StringLength(50)]
        [Display(Name = "Product Code")]
        public string ProductCode { get; set; } = string.Empty;

        [Required]
        [StringLength(200)]
        [Display(Name = "Product Name")]
        public string ProductName { get; set; } = string.Empty;

        [StringLength(500)]
        [Display(Name = "Description")]
        public string? Description { get; set; }

        [Required]
        [Display(Name = "Category")]
        public int CategoryId { get; set; }
        public virtual Category? Category { get; set; }

        [Required]
        [DataType(DataType.Currency)]
        [Display(Name = "Unit Price")]
        public decimal UnitPrice { get; set; }  // Changed from Price

        [Required]
        [DataType(DataType.Currency)]
        [Display(Name = "Cost Price")]
        public decimal CostPrice { get; set; }

        [Required]
        [Display(Name = "Quantity in Stock")]
        public int QuantityInStock { get; set; }  // Changed from StockQuantity

        [Display(Name = "Reorder Level")]
        public int ReorderLevel { get; set; } = 5;

        [StringLength(50)]
        [Display(Name = "Unit")]
        public string? Unit { get; set; }

        [Display(Name = "Active")]
        public bool IsActive { get; set; } = true;

        [DataType(DataType.DateTime)]
        [Display(Name = "Date Added")]
        public DateTime DateAdded { get; set; } = DateTime.Now;

        [StringLength(450)]
        [Display(Name = "Created By")]
        public string? CreatedBy { get; set; }

        [Display(Name = "SKU")]
        public string? SKU { get; set; }  // Keep this if you need it

        [Display(Name = "Image")]
        public string? ImagePath { get; set; }  // Keep this if you need it

        [Display(Name = "Low Stock Alert")]
        public int LowStockThreshold { get; set; } = 5;  // Keep this if you need it
    }
}