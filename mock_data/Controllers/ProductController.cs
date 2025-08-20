using Microsoft.AspNetCore.Mvc;
using mock_data.Models;

namespace mock_data.Controllers
{
    public class ProductController : Controller
    {
        public static class MockDataStore
        {
            public static List<Product> Items = new List<Product> 
            {
              new Product { Id = 1, Name = "Apple iPhone 14", Description = "Latest model of Apple iPhone with advanced camera features." },
              new Product { Id = 2, Name = "Samsung Galaxy S23", Description = "Flagship Samsung smartphone with high-resolution display." },
              new Product { Id = 3, Name = "Sony WH-1000XM5 Headphones", Description = "Industry-leading noise cancelling wireless headphones." },
              new Product { Id = 4, Name = "Dell XPS 13 Laptop", Description = "Compact and powerful ultrabook with Intel i7 processor." },
              new Product { Id = 5, Name = "Amazon Echo Dot (5th Gen)", Description = "Smart speaker with Alexa voice assistant and improved sound." }
            };
        }
        public IActionResult Index(Product newProduct)
        {
            return View(MockDataStore.Items);
        }
        public IActionResult Create()
        {
            
            return View();
        }
        [HttpPost]
        public IActionResult Create(Product item)
        {
            if (ModelState.IsValid)
            {
                int newId = MockDataStore.Items.Max(i => i.Id) + 1;
                item.Id = newId;
                MockDataStore.Items.Add(item);
                return RedirectToAction("Index");
            }
            return View(item);
        }
        public IActionResult Edit(int id)
        {
            var item = MockDataStore.Items.FirstOrDefault(i => i.Id == id);
            if (item == null) return NotFound();
            return View(item);
        }

        // UPDATE - Post edited item
        [HttpPost]
        public IActionResult Edit(Product item)
        {
            if (ModelState.IsValid)
            {
                var existingItem = MockDataStore.Items.FirstOrDefault(i => i.Id == item.Id);
                if (existingItem == null) return NotFound();

                existingItem.Name = item.Name;
                existingItem.Description = item.Description;

                return RedirectToAction("Index");
            }
            return View(item);
        }
        public IActionResult Delete(int id)
        {
            var item = MockDataStore.Items.FirstOrDefault(i => i.Id == id);
            if (item == null) return NotFound();
            return View(item);
        }

        // DELETE - Confirm delete
        [HttpPost, ActionName("Delete")]
        public IActionResult DeleteConfirmed(int id)
        {
            var item = MockDataStore.Items.FirstOrDefault(i => i.Id == id);
            if (item == null) return NotFound();

            MockDataStore.Items.Remove(item);
            return RedirectToAction("Index");
        }
    }
}