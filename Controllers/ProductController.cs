
using Microsoft.AspNetCore.Mvc;
using ProductModuleInventory.Models;

namespace ProductModuleInventory.Controllers
{
    public class ProductController : Controller
    {
        private static List<Product> products = new List<Product>
        {
            new Product
            {
                ProductId = 1,
                ProductName = "Laptop",
                Quantity = 10,
                Price = 55000
            },
            new Product
            {
                ProductId = 2,
                ProductName = "Keyboard",
                Quantity = 20,
                Price = 1200
            }
        };

        public IActionResult Index()
        {
            return View(products);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Product product)
        {
            if (ModelState.IsValid)
            {
                product.ProductId = products.Count == 0
                    ? 1
                    : products.Max(p => p.ProductId) + 1;

                products.Add(product);
                return RedirectToAction("Index");
            }

            return View(product);
        }

        public IActionResult Edit(int id)
        {
            var product = products.FirstOrDefault(p => p.ProductId == id);

            if (product == null)
                return NotFound();

            return View(product);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Product updatedProduct)
        {
            if (ModelState.IsValid)
            {
                var product = products.FirstOrDefault(
                    p => p.ProductId == updatedProduct.ProductId);

                if (product == null)
                    return NotFound();

                product.ProductName = updatedProduct.ProductName;
                product.Quantity = updatedProduct.Quantity;
                product.Price = updatedProduct.Price;

                return RedirectToAction("Index");
            }

            return View(updatedProduct);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id)
        {
            var product = products.FirstOrDefault(p => p.ProductId == id);

            if (product != null)
                products.Remove(product);

            return RedirectToAction("Index");
        }
    }
}
