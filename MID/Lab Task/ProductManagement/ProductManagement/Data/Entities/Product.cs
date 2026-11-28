using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
namespace ProductManagement.Data.Entities;

public partial class Product
{
    [Key]
    public int ProductId { get; set; }
    [Required (ErrorMessage = "Product Name is required")]
    public string ProductName { get; set; } = null!;
    
    [Required(ErrorMessage = "Price is required")]
    public string Category { get; set; } = null!;
}
