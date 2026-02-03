using Microsoft.AspNetCore.Mvc;
using SimpleStore.BLL.Services;
using SimpleStore.DAL.Models;

namespace SimpleStore.Web.Controllers
{
    public class ProductController : Controller
    {
        private readonly IProductService _service;

        // Dependency Injection (Service Layer only)
        public ProductController(IProductService service)
        {
            _service = service;
        }

        // READ: Product List
        public IActionResult Index()
        {
            var products = _service.GetAllProducts();
            return View(products);
        }

        // CREATE: Show Form
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        // CREATE: Handle Form Submit
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Product product)
        {
            if (!ModelState.IsValid)
            {
                return View(product);
            }

            _service.AddProduct(product);
            return RedirectToAction(nameof(Index));
        }

        // UPDATE: Show Edit Form
        [HttpGet]
        public IActionResult Edit(int id)
        {
            var product = _service.GetProduct(id);
            if (product == null)
            {
                return NotFound();
            }
            return View(product);
        }

        // UPDATE: Handle Edit Submit
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Product product)
        {
            if (!ModelState.IsValid)
            {
                return View(product);
            }

            _service.UpdateProduct(product);
            return RedirectToAction(nameof(Index));
        }

        // DELETE: Confirmation Page
        [HttpGet]
        public IActionResult Delete(int id)
        {
            var product = _service.GetProduct(id);
            if (product == null)
            {
                return NotFound();
            }
            return View(product);
        }

        // DELETE: Execute
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            _service.DeleteProduct(id);
            return RedirectToAction(nameof(Index));
        }
    }
}