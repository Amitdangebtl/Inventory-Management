using Microsoft.AspNetCore.Mvc;
using System.Net.Http;
using System.Runtime.Intrinsics.Arm;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using UIInventoryManagement.Models;

namespace UIInventoryManagement.Controllers
{
    public class InventoryMVCController : Controller
    {
        private readonly HttpClient client = new HttpClient();
        private const string baseUrl = "https://localhost:7200/api/InventoryManagement/";

        // 1. Login Page open
        [HttpGet]
        public IActionResult AdminLogin()
        {
            return View("~/Views/Inventory/Login.cshtml");
        }

        // 2. Login API call
        [HttpPost]
        public async Task<IActionResult> AdminLogin(string userName, string password)
        {
            string url = baseUrl + "AdminLogin?userName=" + userName + "&password=" + password;
            Console.WriteLine("API HITTING → " + url);

            var response = await client.PostAsync(url, null);
            string result = await response.Content.ReadAsStringAsync();

            if (result.Contains("Failed"))
            {
                ViewBag.Error = "Login Failed ❌ Invalid Credentials!";
                return View("~/Views/Inventory/Login.cshtml");
            }


            return RedirectToAction("Dashboard", "InventoryMVC");
        }

        // 3. Dashboard open after login
       

        [HttpGet]
        public async Task<IActionResult> ProductList()
        {
            var response = await client.GetAsync(baseUrl + "GetProductList");
            string jsonData = await response.Content.ReadAsStringAsync();

            var products = JsonSerializer.Deserialize<List<Product>>(jsonData, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            return View("~/Views/Inventory/GetProductList.cshtml", products);
        }

        // 1. Add Product Page open
        [HttpGet]
        public IActionResult AddProductView()
        {
            return View("~/Views/Inventory/AddProduct.cshtml");
        }

        // ➕ Submit Product to API
        [HttpPost]
        public async Task<IActionResult> AddProduct(Product p)
        {
            var json = JsonSerializer.Serialize(p);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await client.PostAsync(baseUrl + "AddProduct", content);
            var result = await response.Content.ReadAsStringAsync();

            ViewBag.Msg = result;
            return View("~/Views/Inventory/AddProduct.cshtml");
        }

        [HttpGet]
        public IActionResult UpdateProductView()
        {
            return View("~/Views/Inventory/UpdateProduct.cshtml");
        }

        // ✏ Call API to Update Product
        [HttpPost]
        public async Task<IActionResult> UpdateProduct(Product p)
        {
            var json = JsonSerializer.Serialize(p);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            // HTTP PUT call using PostAsync + Method override
            var request = new HttpRequestMessage(HttpMethod.Put, baseUrl + "UpdateProduct")
            {
                Content = content
            };

            var response = await client.SendAsync(request);
            ViewBag.Msg = await response.Content.ReadAsStringAsync();

            return View("~/Views/Inventory/UpdateProduct.cshtml");
        }

        [HttpGet]
        public IActionResult DeleteProductView()
        {
            return View("~/Views/Inventory/DeleteProduct.cshtml");
        }

        // 🗑 Call API to Delete Product
        [HttpPost]
        public async Task<IActionResult> DeleteProduct(int productId)
        {
            var request = new HttpRequestMessage(HttpMethod.Delete, baseUrl + "DeleteProduct?productId=" + productId);
            var response = await client.SendAsync(request);
            ViewBag.Msg = await response.Content.ReadAsStringAsync();

            return View("~/Views/Inventory/DeleteProduct.cshtml");
        }
        [HttpGet]
        public IActionResult AddStockView()
        {
            return View("~/Views/Inventory/AddStock.cshtml");
        }

        // 📦 Send stock update request to API (PUT/POST override)
        [HttpPost]
        public async Task<IActionResult> AddStock(int productId, int qty)
        {
            var payload = new { productId, qty };
            var json = JsonSerializer.Serialize(payload);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await client.PostAsync(baseUrl + "AddStock", content);
            ViewBag.Msg = await response.Content.ReadAsStringAsync();

            return View("~/Views/Inventory/AddStock.cshtml");
        }

        [HttpGet]
        public IActionResult RemoveStockView()
        {
            return View("~/Views/Inventory/RemoveStock.cshtml");
        }

        // 📦 Call API to Remove Stock
        [HttpPost]
        public async Task<IActionResult> RemoveStock(int productId, int qty)
        {
            var payload = new { productId, qty };
            var json = JsonSerializer.Serialize(payload);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await client.PostAsync(baseUrl + "RemoveStock", content);
            ViewBag.Msg = await response.Content.ReadAsStringAsync();

            return View("~/Views/Inventory/RemoveStock.cshtml");
        }

        [HttpGet]
        public IActionResult StockHistoryView()
        {
            return View("~/Views/Inventory/StockHistory.cshtml");
        }

        // 📜 Call API to get stock history
        [HttpPost]
        public async Task<IActionResult> GetStockHistory(int productId)
        {
            var response = await client.GetAsync(baseUrl + "GetStockHistory?productId=" + productId);
            var jsonData = await response.Content.ReadAsStringAsync();

            ViewBag.Json = jsonData; // store raw JSON for UI table
            return View("~/Views/Inventory/StockHistory.cshtml");
        }
        [HttpGet]
        public IActionResult SearchProductView()
        {
            return View("~/Views/Inventory/SearchProduct.cshtml");
        }

        // 🔍 Call API to search product
        [HttpPost]
        public async Task<IActionResult> SearchProduct(string name)
        {
            var response = await client.GetAsync(baseUrl + "SearchProduct?name=" + name);
            var jsonData = await response.Content.ReadAsStringAsync();

            ViewBag.Json = jsonData;
            return View("~/Views/Inventory/SearchProduct.cshtml");
        }

        [HttpGet]
        public IActionResult Dashboard()
        {
            return View("~/Views/Inventory/Dashboard.cshtml");
        }
    }
}
