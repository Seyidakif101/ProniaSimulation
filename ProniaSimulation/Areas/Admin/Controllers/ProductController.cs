using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using ProniaSimulation.Context;
using ProniaSimulation.Helper;
using ProniaSimulation.Models;
using ProniaSimulation.ViewModels.ProductViewModels;
using System.Threading.Tasks;

namespace ProniaSimulation.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class ProductController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _environment;
        private readonly string _folderPath;
        public  ProductController(AppDbContext context,IWebHostEnvironment environment)
        {
            _context = context;
            _environment = environment;
            _folderPath = Path.Combine(_environment.WebRootPath,"assets", "images");
        }
        public async Task<IActionResult> Index()
        {
            var products = await _context.Products.Select(x => new ProductGetVM()
            {
                Id=x.Id,
                Name=x.Name,
                Description=x.Description,
                ImagePath=x.ImagePath,
                Price=x.Price,
                Reyting=x.Reyting,
                CategoryName=x.Category.Name
            }).ToListAsync();
            return View(products);
        }
        public async Task<IActionResult> Create()
        {
            await _sendCategoryViewBag();
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Create(ProductCreateVM vm)
        {
            await _sendCategoryViewBag();
            if (!ModelState.IsValid)
            {
                return View(vm);
            }
            var existCategory = await _context.Categories.AnyAsync(x => x.Id == vm.CategoryId);
            if (!existCategory)
            {
                ModelState.AddModelError("CategoryId", "Bele bir category yocdur");
                return View(vm);
            }
            if (!vm.Image.CheckSize(2))
            {
                ModelState.AddModelError("Image", "Olcu 2 mb cox ola bil,mez");
                return View(vm);
            }
            if (!vm.Image.CheckType("image"))
            {
                ModelState.AddModelError("Image", " Type image olmadi");
                return View(vm);
            }
            string uniqueFileName = await vm.Image.FileUploadAsync(_folderPath);
            Product product = new()
            {
                Name=vm.Name,
                Description=vm.Description,
                Reyting=vm.Reyting,
                Price=vm.Price,
                CategoryId=vm.CategoryId,
                ImagePath=uniqueFileName,
            };
            await _context.Products.AddAsync(product);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        public async Task<IActionResult> Update(int id)
        {
            var product = await _context.Products.FindAsync(id);
            if(product is null)
            {
                return NotFound();
            }
            ProductUpdateVM vm = new()
            {
                Name=product.Name,
                Description=product.Description,
                Reyting=product.Reyting,
                Price=product.Price,
                CategoryId=product.CategoryId
            };
            await _sendCategoryViewBag();
            return View(vm);
        }
        [HttpPost]
        public async Task<IActionResult> Update(ProductUpdateVM vm)
        {
            await _sendCategoryViewBag();
            if (!ModelState.IsValid)
            {
                return View(vm);
            }
            var existCategory = await _context.Categories.AnyAsync(x => x.Id == vm.CategoryId);
            if (!existCategory)
            {
                ModelState.AddModelError("CategoryId", "Bele bir category yocdur");
                return View(vm);
            }
            if (!vm.Image?.CheckSize(2)??false)
            {
                ModelState.AddModelError("Image", "Olcu 2 mb cox ola bil,mez");
                return View(vm);
            }
            if (!vm.Image?.CheckType("image")??false)
            {
                ModelState.AddModelError("Image", " Type image olmadi");
                return View(vm);
            }
            var existProduct = await _context.Products.FindAsync(vm.Id);
            existProduct.Name = vm.Name;
            existProduct.Description = vm.Description;
            existProduct.CategoryId = vm.CategoryId;
            existProduct.Price = vm.Price;
            existProduct.Reyting = vm.Reyting;
            if(vm.Image is { })
            {
                string uniqueFileName = await vm.Image.FileUploadAsync(_folderPath);
                string oldFileName = Path.Combine(_folderPath, existProduct.ImagePath);
                ExectionMethods.FileDelete(oldFileName);
                existProduct.ImagePath = uniqueFileName;
            }
            _context.Products.Update(existProduct);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));

        }
        public async Task<IActionResult> Delete(int id)
        {
            var product = await _context.Products.FindAsync(id);
            if(product is null)
            {
                return NotFound();
            }
            _context.Products.Remove(product);
            await _context.SaveChangesAsync();
            string deleteFileName = Path.Combine(_folderPath, product.ImagePath);
            ExectionMethods.FileDelete(deleteFileName);
            return RedirectToAction(nameof(Index));

        }

        private async Task _sendCategoryViewBag()
        {
            var category = await _context.Categories.Select(x=>new SelectListItem()
            {
                Value=x.Id.ToString(),
                Text=x.Name
            }).ToListAsync();
            ViewBag.Categories = category;
        }
    }
}
