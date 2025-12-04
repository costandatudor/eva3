using System;
using System.Linq;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using DepozitApp.Models;

namespace DepozitApp.Controllers
{
 public class ProductsController : Controller
 {
 private readonly DepozitContext _context;

 public ProductsController(DepozitContext context)
 {
 _context = context;
 }

 // GET: Products
 public IActionResult Index(string searchString, string category, string sortOrder)
 {
 ViewData["CurrentFilter"] = searchString;
 ViewData["CurrentCategory"] = category;
 ViewData["PriceSortParm"] = String.IsNullOrEmpty(sortOrder) ? "price_desc" : "";
 ViewData["QuantitySortParm"] = sortOrder == "qty" ? "qty_desc" : "qty";

 var products = from p in _context.Products select p;

 if (!String.IsNullOrEmpty(searchString))
 {
 products = products.Where(p => p.Name.Contains(searchString));
 }
 if (!String.IsNullOrEmpty(category))
 {
 products = products.Where(p => p.Category == category);
 }

 switch (sortOrder)
 {
 case "price_desc":
 products = products.OrderByDescending(p => p.Price);
 break;
 case "qty":
 products = products.OrderBy(p => p.Quantity);
 break;
 case "qty_desc":
 products = products.OrderByDescending(p => p.Quantity);
 break;
 default:
 products = products.OrderBy(p => p.Price);
 break;
 }

 ViewData["Categories"] = _context.Products.Select(p => p.Category).Distinct().ToList();

 return View(products.AsNoTracking().ToList());
 }

 // GET: Products/Details/5
 public IActionResult Details(int? id)
 {
 if (id == null) return NotFound();

 var product = _context.Products.FirstOrDefault(p => p.Id == id);
 if (product == null) return NotFound();

 return View(product);
 }

 // GET: Products/Create
 public IActionResult Create()
 {
 return View();
 }

 // POST: Products/Create
 [HttpPost]
 [ValidateAntiForgeryToken]
 public IActionResult Create(Product product)
 {
 if (ModelState.IsValid)
 {
 product.CreatedAt = DateTime.Now;
 _context.Add(product);
 _context.SaveChanges();
 return RedirectToAction(nameof(Index));
 }
 return View(product);
 }

 // GET: Products/Edit/5
 public IActionResult Edit(int? id)
 {
 if (id == null) return NotFound();
 var product = _context.Products.Find(id);
 if (product == null) return NotFound();
 return View(product);
 }

 // POST: Products/Edit/5
 [HttpPost]
 [ValidateAntiForgeryToken]
 public IActionResult Edit(int id, Product product)
 {
 if (id != product.Id) return NotFound();
 if (ModelState.IsValid)
 {
 try
 {
 _context.Update(product);
 _context.SaveChanges();
 }
 catch (DbUpdateConcurrencyException)
 {
 if (!_context.Products.Any(e => e.Id == product.Id)) return NotFound();
 else throw;
 }
 return RedirectToAction(nameof(Index));
 }
 return View(product);
 }

 // GET: Products/Delete/5
 public IActionResult Delete(int? id)
 {
 if (id == null) return NotFound();
 var product = _context.Products.FirstOrDefault(p => p.Id == id);
 if (product == null) return NotFound();
 return View(product);
 }

 // POST: Products/Delete/5
 [HttpPost, ActionName("Delete")]
 [ValidateAntiForgeryToken]
 public IActionResult DeleteConfirmed(int id)
 {
 var product = _context.Products.Find(id);
 if (product != null)
 {
 _context.Products.Remove(product);
 _context.SaveChanges();
 }
 return RedirectToAction(nameof(Index));
 }
 }
}
