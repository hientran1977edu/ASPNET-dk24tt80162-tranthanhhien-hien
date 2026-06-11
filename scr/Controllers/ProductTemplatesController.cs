using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using WebsiteBanLaptop.Data;
using WebsiteBanLaptop.Models;
using Microsoft.AspNetCore.Http;

namespace WebsiteBanLaptop.Controllers
{
    public class ProductTemplatesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ProductTemplatesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // 1. TRANG DANH SÁCH MẪU MÁY (GET: ProductTemplates)
        public async Task<IActionResult> Index()
        {
            // Chặn nếu không phải Admin
            if (HttpContext.Session.GetString("AdminRole") != "IsAdmin")
                return RedirectToAction("LoginAdmin", "Products");

            return View(await _context.ProductTemplates.ToListAsync());
        }

        // 2. CHI TIẾT MẪU MÁY (GET: ProductTemplates/Details/5)
        public async Task<IActionResult> Details(int? id)
        {
            if (HttpContext.Session.GetString("AdminRole") != "IsAdmin")
                return RedirectToAction("LoginAdmin", "Products");

            if (id == null) return NotFound();

            var productTemplate = await _context.ProductTemplates
                .FirstOrDefaultAsync(m => m.TemplateID == id);
            if (productTemplate == null) return NotFound();

            return View(productTemplate);
        }

        // 3. GIAO DIỆN THÊM MỚI (GET: ProductTemplates/Create)
        public IActionResult Create()
        {
            // Chặn nếu không phải Admin
            if (HttpContext.Session.GetString("AdminRole") != "IsAdmin")
                return RedirectToAction("LoginAdmin", "Products");

            return View();
        }

        // 4. XỬ LÝ THÊM MỚI (POST: ProductTemplates/Create)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("TemplateID,TemplateName,ProductName,Price,CPU,RAM,HardDrive,VGA,ScreenSize,ButtonColorClass")] ProductTemplate productTemplate)
        {
            if (HttpContext.Session.GetString("AdminRole") != "IsAdmin")
                return RedirectToAction("LoginAdmin", "Products");

            if (ModelState.IsValid)
            {
                _context.Add(productTemplate);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(productTemplate);
        }

        // 5. GIAO DIỆN SỬA (GET: ProductTemplates/Edit/5)
        public async Task<IActionResult> Edit(int? id)
        {
            if (HttpContext.Session.GetString("AdminRole") != "IsAdmin")
                return RedirectToAction("LoginAdmin", "Products");

            if (id == null) return NotFound();

            var productTemplate = await _context.ProductTemplates.FindAsync(id);
            if (productTemplate == null) return NotFound();
            return View(productTemplate);
        }

        // 6. XỬ LÝ SỬA (POST: ProductTemplates/Edit/5)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("TemplateID,TemplateName,ProductName,Price,CPU,RAM,HardDrive,VGA,ScreenSize,ButtonColorClass")] ProductTemplate productTemplate)
        {
            if (HttpContext.Session.GetString("AdminRole") != "IsAdmin")
                return RedirectToAction("LoginAdmin", "Products");

            if (id != productTemplate.TemplateID) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(productTemplate);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ProductTemplateExists(productTemplate.TemplateID)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }
            return View(productTemplate);
        }

        // 7. GIAO DIỆN XÓA (GET: ProductTemplates/Delete/5)
        public async Task<IActionResult> Delete(int? id)
        {
            if (HttpContext.Session.GetString("AdminRole") != "IsAdmin")
                return RedirectToAction("LoginAdmin", "Products");

            if (id == null) return NotFound();

            var productTemplate = await _context.ProductTemplates
                .FirstOrDefaultAsync(m => m.TemplateID == id);
            if (productTemplate == null) return NotFound();

            return View(productTemplate);
        }

        // 8. XỬ LÝ XÓA (POST: ProductTemplates/Delete/5)
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            if (HttpContext.Session.GetString("AdminRole") != "IsAdmin")
                return RedirectToAction("LoginAdmin", "Products");

            var productTemplate = await _context.ProductTemplates.FindAsync(id);
            if (productTemplate != null)
            {
                _context.ProductTemplates.Remove(productTemplate);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool ProductTemplateExists(int id)
        {
            return _context.ProductTemplates.Any(e => e.TemplateID == id);
        }
    }
}