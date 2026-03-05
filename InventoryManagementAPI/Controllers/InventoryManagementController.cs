using InventoryManagementAPI.Models;
using Microsoft.AspNetCore.Mvc;
using System.Linq;

namespace InventoryManagementAPI.Controllers
{
   
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class InventoryManagementController : ControllerBase
    {
        private readonly InventoryDbContext _db;

        public InventoryManagementController(InventoryDbContext db)
        {
            _db = db;
        }

        // 1. Admin Login
        [HttpPost]
        public IActionResult AdminLogin(string userName, string password)
        {
            // ❗ You earlier used _db.AdminUsers but DbContext had wrong naming conflict
            var admin = _db.AdminUsers
                .FirstOrDefault(a => a.UserName == userName && a.PasswordHash == password);

            if (admin == null)
                return Ok("Login Failed ❌");

            return Ok("Login Success ✅");
        }

        // 2. Product List
        [HttpGet]
        public IActionResult GetProductList()
        {
            return Ok(_db.Products.Select(p => new {
                p.ProductId,
                p.ProductName,
                p.Category,
                p.Price,
                p.Quantity
            }).ToList());
        }

        // 3. Add Product
        [HttpPost]
        public IActionResult AddProduct(Product p)
        {
            _db.Products.Add(p);
            _db.SaveChanges();
            return Ok("Product Added Successfully ➕");
        }

        // 4. Update Product
        [HttpPut]
        public IActionResult UpdateProduct(Product p)
        {
            _db.Products.Update(p);
            _db.SaveChanges();
            return Ok("Product Updated Successfully ✏");
        }

        // 5. Delete Product
        [HttpDelete]
        public IActionResult DeleteProduct(int productId)
        {
            var p = _db.Products.Find(productId);
            if (p == null) return Ok("Product Not Found ❗");

            _db.Products.Remove(p);
            _db.SaveChanges();
            return Ok("Product Deleted Successfully 🗑");
        }

        // 6. Add Stock
        [HttpPost]
        public IActionResult AddStock(int productId, int qty)
        {
            var p = _db.Products.Find(productId);
            if (p == null) return Ok("Product Not Found ❗");

            p.Quantity += qty;
            _db.SaveChanges();

            // ❗ Earlier your model name was mismatching (StockTransaction vs StockTransactions)
            _db.StockTransactions.Add(new StockTransaction
            {
                ProductId = productId,
                ChangeQuantity = qty,
                TransactionType = "ADD"
            });
            _db.SaveChanges();

            return Ok("Stock Added Successfully 📦↑");
        }

        // 7. Remove Stock
        [HttpPost]
        public IActionResult RemoveStock(int productId, int qty)
        {
            var p = _db.Products.Find(productId);
            if (p == null) return Ok("Product Not Found ❗");

            p.Quantity -= qty;
            _db.SaveChanges();

            _db.StockTransactions.Add(new StockTransaction
            {
                ProductId = productId,
                ChangeQuantity = -qty,
                TransactionType = "REMOVE"
            });
            _db.SaveChanges();

            return Ok("Stock Removed Successfully 📦↓");
        }

        // 8. Stock History
        [HttpGet]
        public IActionResult GetStockHistory(int productId)
        {
            var list = _db.StockTransactions
                .Where(s => s.ProductId == productId)
                .Select(s => new {
                    s.TransactionId,
                    Product = _db.Products.Where(p => p.ProductId == s.ProductId)
                                         .Select(p => p.ProductName)
                                         .FirstOrDefault(),
                    s.ChangeQuantity,
                    s.TransactionType,
                    s.TransactionDate
                }).ToList();

            return Ok(list);
        }

        // 9. Search Product
        [HttpGet]
        public IActionResult SearchProduct(string name)
        {
            var list = _db.Products
                .Where(p => p.ProductName.Contains(name))
                .Select(p => new {
                    p.ProductId,
                    p.ProductName,
                    p.Category,
                    p.Price,
                    p.Quantity
                }).ToList();

            return Ok(list);
        }
    }
}