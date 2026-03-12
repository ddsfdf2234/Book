using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Book.Models;
using Book.Data;
using Microsoft.AspNetCore.Authorization;

namespace Book.Controllers
{
    public class RecipesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public RecipesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: /Recipes - доступно всем (включая неавторизованных)
        [AllowAnonymous]
        public async Task<IActionResult> Index(string searchString, string sortOrder, int? categoryId)
        {
            // Настройка сортировки
            ViewBag.CurrentSort = sortOrder;
            ViewBag.TitleSortParm = string.IsNullOrEmpty(sortOrder) ? "title_desc" : "";
            ViewBag.DateSortParm = sortOrder == "date" ? "date_desc" : "date";
            ViewBag.CurrentFilter = searchString;
            ViewBag.CategoryId = categoryId;

            // Базовый запрос с включением связанных данных
            var recipes = _context.Recipes
                .Include(r => r.Author)
                .Include(r => r.Category)
                .AsQueryable();

            // Фильтрация по категории
            if (categoryId.HasValue && categoryId > 0)
            {
                recipes = recipes.Where(r => r.IdCategory == categoryId);
            }

            // Поиск по названию или описанию
            if (!string.IsNullOrEmpty(searchString))
            {
                recipes = recipes.Where(r => r.TitleRecipe.Contains(searchString)
                    || r.DecribeRecipe.Contains(searchString));
            }

            // Сортировка
            recipes = sortOrder switch
            {
                "title_desc" => recipes.OrderByDescending(r => r.TitleRecipe),
                "date" => recipes.OrderBy(r => r.DateCreate),
                "date_desc" => recipes.OrderByDescending(r => r.DateCreate),
                _ => recipes.OrderBy(r => r.TitleRecipe),
            };

            // Получаем список категорий для фильтра
            ViewBag.Categories = await _context.Categories.ToListAsync();

            return View(await recipes.ToListAsync());
        }

        // GET: /Recipes/Details/5 - доступно всем
        [AllowAnonymous]
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var recipe = await _context.Recipes
                .Include(r => r.Author)
                .Include(r => r.Category)
                .FirstOrDefaultAsync(m => m.IdRecipe == id);

            if (recipe == null)
            {
                return NotFound();
            }

            return View(recipe);
        }
    }
}