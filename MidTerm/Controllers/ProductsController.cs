using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using MidTerm.Data;
using MidTerm.Models;

namespace MidTerm.Controllers
{
    public class ProductsController : Controller
    {
        private ProductRepository repoProduct = new ProductRepository();
        private CategoryRepository repoCategory = new CategoryRepository();

        public void LoadCategories(int? categoryId = null)
        {
            ViewBag.Categories = new SelectList(
                repoCategory.GetAll(),
                "CategoryId",
                "CategoryName",
                categoryId);
        }

        

        // GET: Products
        public ActionResult Index(string keyword, int? categoryId)
        {
            
            try
            {
                List<Product> allProducts = repoProduct.GetAll();

                ViewBag.TotalProducts = allProducts.Count;
                ViewBag.TotalQuantity = allProducts.Sum(p => (long)p.Quantity);
                ViewBag.TotalInventoryValue = allProducts.Sum(p => p.InventoryValue);

                LoadCategories(categoryId);

                ViewBag.Keyword = keyword;

                List<Product> products = repoProduct.Search(keyword, categoryId);

                return View(products);
            }

            catch (Exception)
            {
                ViewBag.ErrorMessage = "Check your database connection.";
                ViewBag.Categories = new SelectList(new List<Category>(), "CategoryId", "CategoryName");
                ViewBag.TotalProducts = 0;
                ViewBag.TotalQuantity = 0L;
                ViewBag.TotalInventoryValue = 0m;

                return View(new List<Product>());
            }
        }

        // GET: Products/Details/5
        public ActionResult Details(int id)
        {
            if (id <= 0)
            {
                return new HttpStatusCodeResult(400);
            }

            try
            {
                Product product = repoProduct.GetById(id);

                if (product == null)
                {
                    return HttpNotFound();
                }

                return View(product);
            }
            catch (Exception)
            {
                return Content("Desole, Could not load the product.");
            }
        }

        // GET: Products/Create
        public ActionResult Create()
        {
            try
            {
                LoadCategories();

                Product product = new Product();
                product.IsActive = true;

                return View(product);
            }
            catch (Exception)
            {
                return Content("Desole, Could not load categories.");
            }
        }

        // POST: Products/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Product product)
        {
            try
            {
                CheckProduct(product);

                if (ModelState.IsValid)
                {
                    repoProduct.Add(product);
                    return RedirectToAction("Index");
                }
            }
            catch (Exception)
            {
                ModelState.AddModelError("", "Desole, Could not save the product.");
            }

            try
            {
                LoadCategories(product.CategoryId);
            }
            catch (Exception)
            {
                return Content("Sorry, Could not load categories.");
            }

            return View(product);
        }



        // GET: Products/Edit/5
        public ActionResult Edit(int id)
        {
            if (id <= 0)
            {
                return new HttpStatusCodeResult(400);
            }

            try
            {
                Product product = repoProduct.GetById(id);

                if (product == null)
                {
                    return HttpNotFound();
                }

                LoadCategories(product.CategoryId);

                return View(product);
            }
            catch (Exception)
            {
                return Content("Desole, Could not load the product.");
            }
        }





        // POST: Products/Edit
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(Product product)
        {
            if (product.ProductId <= 0)
            {
                return new HttpStatusCodeResult(400);
            }

            try
            {
                Product oldProduct = repoProduct.GetById(product.ProductId);

                if (oldProduct == null)
                {
                    return HttpNotFound();
                }

                CheckProduct(product);

                if (ModelState.IsValid)
                {
                    repoProduct.Update(product);
                    return RedirectToAction("Index");
                }
            }
            catch (Exception)
            {
                ModelState.AddModelError("", "Could not update the product.");
            }

            try
            {
                LoadCategories(product.CategoryId);
            }
            catch (Exception)
            {
                return Content("Desole, Could not load categories.");
            }

            return View(product);
        }


        // GET: Products/Delete/5
        public ActionResult Delete(int id)
        {
            if (id <= 0)
            {
                return new HttpStatusCodeResult(400);
            }

            try
            {
                Product product = repoProduct.GetById(id);

                if (product == null)
                {
                    return HttpNotFound();
                }

                return View(product);
            }
            catch (Exception)
            {
                return Content("Could not load the product.");
            }
        }

        // POST: Products/Delete/5
        [HttpPost]
        [ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            if (id <= 0)
            {
                return new HttpStatusCodeResult(400);
            }

            try
            {
                Product product = repoProduct.GetById(id);

                if (product == null)
                {
                    return HttpNotFound();
                }

                repoProduct.Delete(id);

                return RedirectToAction("Index");
            }
            catch (Exception)
            {
                return Content("Could not delete the product.");
            }
        }







        // GET: Products/LowStock
        public ActionResult LowStock()
        {
            try
            {
                List<Product> products = repoProduct.GetLowStockProducts();

                return View(products);
            }
            catch (Exception)
            {
                return Content("Could not load low stock products.");
            }
        }

        public void CheckProduct(Product product)
        {
            if (product.SalePrice <= product.PurchasePrice)
            {
                ModelState.AddModelError(
                    "SalePrice",
                    "Care for Profit, Sale price must be greater than purchase price.");
            }

            if (product.CategoryId <= 0 || repoCategory.GetById(product.CategoryId) == null)

            {
                ModelState.AddModelError(
                    "CategoryId",
                    "Please select a proper category.");
            }

            if (!string.IsNullOrWhiteSpace(product.ProductName) && product.CategoryId > 0)

            {
                if (repoProduct.ExistsDuplicate(
                    product.ProductName,
                    product.CategoryId,
                    product.ProductId))
                {
                    ModelState.AddModelError(
                        "ProductName",
                        "This product already exists in this perticular category.");
                }
            }
        }
    }
}
