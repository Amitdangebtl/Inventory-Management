using Microsoft.AspNetCore.Mvc;
using System.Net.Http;
using System.Runtime.Intrinsics.Arm;
using System.Text.Json;
using System.Threading.Tasks;

namespace InventoryMVC.Controllers
{
    
    public class InventoryMVCController : Controller
    {
        private static readonly HttpClient client = new HttpClient();
        private readonly string baseUrl = "https://localhost:7200/api/InventoryManagement/";

        // ❗ LOGIN untouched hai (nahi change kiya)

        [HttpGet]
        public IActionResult AdminLogin()
        {
            return View("~/Views/Inventory/Login.cshtml");
        }

        [HttpPost]
        public async Task<IActionResult> AdminLogin(string userName, string password)
        {
            string url = baseUrl + "AdminLogin?userName=" + userName + "&password=" + password;
            Console.WriteLine("API HITTING → " + url);

            var response = await client.PostAsync(url, null);
            string result = await response.Content.ReadAsStringAsync();

            if (result.Contains("Failed"))
            {
                ViewBag.Msg = "Login Failed ❌";
                return View("~/Views/Inventory/Login.cshtml");
            }
            HttpContext.Session.SetString("admin", userName);
            // ✔ SUCCESS par CustomerListView open hoga
            return RedirectToAction("AdminDashboard", "InventoryMVC");
        }

        [HttpGet]
        public IActionResult Dashboard()
        {
            if (HttpContext.Session.GetString("admin") == null)
                return RedirectToAction("AdminLogin");

            ViewBag.User = HttpContext.Session.GetString("admin");
            return View("~/Views/Inventory/Dashboard.cshtml");
        }
    }
}