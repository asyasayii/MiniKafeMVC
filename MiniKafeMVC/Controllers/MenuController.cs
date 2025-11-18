using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniKafeMVC.Data;

namespace MiniKafeMVC.Controllers
{
    public class MenuController : Controller
    {
        private readonly CafeContext _context;
        public MenuController(CafeContext context)
        {
            _context = context;
        }
        public async Task<IActionResult> Index()
        {
            var products = await _context.Products.ToListAsync();
            return View(products);
        }
    }
}
