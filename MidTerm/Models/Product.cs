using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace MidTerm.Models
{
    public class Product
    {
        private int productId;
        private string productName;
        private int categoryId;
        private decimal purchasePrice;
        private decimal salePrice;
        private int quantity;
        private int minimumStock;
        private bool isActive;
        private string categoryName;

        public Product()
        {
        }

        public Product(int productId, string productName, int categoryId,
            decimal purchasePrice, decimal salePrice, int quantity,
            int minimumStock, bool isActive)
        {
            this.ProductId = productId;
            this.ProductName = productName;
            this.CategoryId = categoryId;
            this.PurchasePrice = purchasePrice;
            this.SalePrice = salePrice;
            this.Quantity = quantity;
            this.MinimumStock = minimumStock;
            this.IsActive = isActive;
        }

        public int ProductId { get => productId; set => productId = value; }

        [Required]
        [StringLength(100)]
        public string ProductName { get => productName; set => productName = value; }

        [Range(1, int.MaxValue, ErrorMessage = "Please, select a category")]
        public int CategoryId { get => categoryId; set => categoryId = value; }

        [Range(typeof(decimal), "0.01", "9999999",
            ErrorMessage = "price must be greater than 0")]
        public decimal PurchasePrice { get => purchasePrice; set => purchasePrice = value; }

        [Range(typeof(decimal), "0.01", "9999999",
            ErrorMessage = "price must be greater than 0")]
        public decimal SalePrice { get => salePrice; set => salePrice = value; }

        [Range(0, int.MaxValue, ErrorMessage = "cannot be negative")]
        public int Quantity { get => quantity; set => quantity = value; }

        [Range(0, int.MaxValue, ErrorMessage = "stock cannot be negative")]
        public int MinimumStock { get => minimumStock; set => minimumStock = value; }

        public bool IsActive { get => isActive; set => isActive = value; }

        public string CategoryName { get => categoryName; set => categoryName = value; }

        public decimal InventoryValue
        {
            get
            {
                return PurchasePrice * Quantity;
            }
        }

        public string StockStatus
        {
            get
            {
                if (Quantity == 0)
                    return "Sorry, Out of Stock";
                else if (Quantity < MinimumStock)
                    return "Low Stock";
                else
                    return "Available";
            }
        }
    }
}