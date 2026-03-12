using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Book.Models;
using Book.Data;
using Microsoft.AspNetCore.Hosting;

namespace Book.Controllers
{
    public class AdminnController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _webHostEnvironment;

        public AdminnController(ApplicationDbContext context, IWebHostEnvironment webHostEnvironment)
        {
            _context = context;
            _webHostEnvironment = webHostEnvironment;
        }

        // Проверка прав администратора
        private bool IsAdmin()
        {
            int? userRole = HttpContext.Session.GetInt32("UserRole");
            return userRole == 1; // Предполагаем, что роль Admin имеет Id = 1
        }

        // GET: /Adminn
        public IActionResult Index()
        {
            if (!IsAdmin())
            {
                return RedirectToAction("AccessDenied", "Account");
            }

            var recipes = _context.Recipes
                .Include(r => r.Author)
                .Include(r => r.Category)
                .ToList();

            return View("~/Views/Adminn/Index.cshtml", recipes);
        }

        // GET: /Adminn/Create
        public IActionResult Create()
        {
            if (!IsAdmin())
            {
                return RedirectToAction("AccessDenied", "Account");
            }

            ViewBag.Authors = _context.Authors.ToList();
            ViewBag.Categories = _context.Categories.ToList();
            return View("~/Views/Adminn/Create.cshtml");
        }

        // POST: /Adminn/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Recipe recipe, IFormFile? imageFile)
        {
            Console.WriteLine("========== НАЧАЛО СОЗДАНИЯ РЕЦЕПТА ==========");

            if (!IsAdmin())
            {
                Console.WriteLine("Ошибка: пользователь не админ");
                return RedirectToAction("AccessDenied", "Account");
            }

            // Выводим полученные данные
            Console.WriteLine($"Название: {recipe.TitleRecipe}");
            Console.WriteLine($"Описание: {recipe.DecribeRecipe}");
            Console.WriteLine($"Категория ID: {recipe.IdCategory}");
            Console.WriteLine($"Автор ID: {recipe.IdAuthor}");
            Console.WriteLine($"Получен файл изображения: {(imageFile != null ? $"Да, имя={imageFile.FileName}, размер={imageFile.Length}" : "Нет")}");

            // Очищаем ModelState от полей, которые не нужны для валидации
            ModelState.Remove("imageFile");
            ModelState.Remove("Author");
            ModelState.Remove("Category");
            ModelState.Remove("User");
            ModelState.Remove("ImagePath");

            Console.WriteLine($"ModelState.IsValid: {ModelState.IsValid}");

            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values.SelectMany(v => v.Errors);
                foreach (var error in errors)
                {
                    Console.WriteLine($"Ошибка валидации: {error.ErrorMessage}");
                }
            }

            try
            {
                // Обработка загруженного изображения
                if (imageFile != null && imageFile.Length > 0)
                {
                    Console.WriteLine("Начинаем обработку изображения...");

                    // Создаем уникальное имя файла
                    string fileName = Guid.NewGuid().ToString() + Path.GetExtension(imageFile.FileName);
                    string uploadPath = Path.Combine(_webHostEnvironment.WebRootPath, "images", "recipes");

                    Console.WriteLine($"Путь для загрузки: {uploadPath}");

                    // Создаем директорию, если её нет
                    if (!Directory.Exists(uploadPath))
                    {
                        Directory.CreateDirectory(uploadPath);
                        Console.WriteLine("Создана директория для загрузки");
                    }

                    string filePath = Path.Combine(uploadPath, fileName);
                    Console.WriteLine($"Полный путь к файлу: {filePath}");

                    // Сохраняем файл
                    using (var fileStream = new FileStream(filePath, FileMode.Create))
                    {
                        await imageFile.CopyToAsync(fileStream);
                        Console.WriteLine($"Файл сохранен, размер: {fileStream.Length} байт");
                    }

                    // Устанавливаем путь к изображению в модели
                    recipe.ImagePath = "/images/recipes/" + fileName;
                    Console.WriteLine($"Установлен путь к изображению: {recipe.ImagePath}");
                }
                else
                {
                    Console.WriteLine("Изображение не загружено");
                    // Можно установить изображение по умолчанию или оставить null
                    // recipe.ImagePath = "/images/recipes/default.jpg";
                }

                // Устанавливаем дату создания
                recipe.DateCreate = DateTime.Now;
                Console.WriteLine($"Установлена дата создания: {recipe.DateCreate}");

                // Получаем ID текущего пользователя из сессии
                int? userId = HttpContext.Session.GetInt32("UserId");
                if (userId.HasValue)
                {
                    recipe.IdUser = userId.Value;
                    Console.WriteLine($"Установлен ID пользователя: {userId.Value}");
                }
                else
                {
                    Console.WriteLine("ВНИМАНИЕ: ID пользователя не найден в сессии!");
                    // Если нет пользователя в сессии, используем админа по умолчанию (Id=1)
                    recipe.IdUser = 1;
                }

                // Добавляем рецепт в базу данных
                Console.WriteLine("Добавляем рецепт в контекст БД...");
                await _context.Recipes.AddAsync(recipe);

                Console.WriteLine("Сохраняем изменения в БД...");
                int changes = await _context.SaveChangesAsync();
                Console.WriteLine($"Сохранено изменений: {changes}");

                if (changes > 0)
                {
                    Console.WriteLine("РЕЦЕПТ УСПЕШНО СОЗДАН!");
                    Console.WriteLine($"ID нового рецепта: {recipe.IdRecipe}");
                    TempData["SuccessMessage"] = "Рецепт успешно создан!";
                    return RedirectToAction("Index", "Adminn");
                }
                else
                {
                    Console.WriteLine("ОШИБКА: Изменения не были сохранены (changes = 0)");
                    ModelState.AddModelError("", "Не удалось сохранить рецепт в базу данных");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"ОШИБКА при создании рецепта: {ex.Message}");
                Console.WriteLine($"Стек вызовов: {ex.StackTrace}");
                if (ex.InnerException != null)
                {
                    Console.WriteLine($"Внутреннее исключение: {ex.InnerException.Message}");
                }

                ModelState.AddModelError("", "Произошла ошибка при создании рецепта: " + ex.Message);
            }

            // Если дошли до сюда - значит была ошибка
            Console.WriteLine("Возвращаемся на форму создания из-за ошибок");

            // Загружаем списки для выпадающих списков
            ViewBag.Authors = await _context.Authors.ToListAsync();
            ViewBag.Categories = await _context.Categories.ToListAsync();

            return View("~/Views/Adminn/Create.cshtml", recipe);
        }
        // GET: /Adminn/Edit/5
        public IActionResult Edit(int id)
        {
            if (!IsAdmin())
            {
                return RedirectToAction("AccessDenied", "Account");
            }

            var recipe = _context.Recipes.Find(id);
            if (recipe == null)
            {
                return NotFound();
            }

            ViewBag.Authors = _context.Authors.ToList();
            ViewBag.Categories = _context.Categories.ToList();

            return View("~/Views/Adminn/Edit.cshtml", recipe);
        }

        // POST: /Adminn/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Recipe recipe, IFormFile? imageFile)
        {
            Console.WriteLine("========== НАЧАЛО РЕДАКТИРОВАНИЯ ==========");
            Console.WriteLine($"ID из маршрута: {id}");
            Console.WriteLine($"ID из модели: {recipe.IdRecipe}");
            Console.WriteLine($"Название: {recipe.TitleRecipe}");
            Console.WriteLine($"Категория ID: {recipe.IdCategory}");
            Console.WriteLine($"Автор ID: {recipe.IdAuthor}");
            Console.WriteLine($"Описание: {recipe.DecribeRecipe}");

            if (!IsAdmin())
            {
                Console.WriteLine("Ошибка: пользователь не админ");
                return RedirectToAction("AccessDenied", "Account");
            }

            if (id != recipe.IdRecipe)
            {
                Console.WriteLine("Ошибка: ID не совпадают");
                return NotFound();
            }

            // Очищаем ModelState от полей, которые не приходят
            ModelState.Remove("imageFile");
            ModelState.Remove("Author");
            ModelState.Remove("Category");
            ModelState.Remove("User");

            Console.WriteLine($"ModelState.IsValid: {ModelState.IsValid}");

            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values.SelectMany(v => v.Errors);
                foreach (var error in errors)
                {
                    Console.WriteLine($"Ошибка валидации: {error.ErrorMessage}");
                }
            }

            try
            {
                // Получаем существующий рецепт из базы
                Console.WriteLine("Получаем существующий рецепт из БД...");
                var existingRecipe = await _context.Recipes
                    .AsNoTracking()
                    .FirstOrDefaultAsync(r => r.IdRecipe == id);

                if (existingRecipe == null)
                {
                    Console.WriteLine($"Рецепт с ID {id} не найден в БД");
                    return NotFound();
                }

                Console.WriteLine($"Существующий рецепт: Название={existingRecipe.TitleRecipe}, Категория={existingRecipe.IdCategory}, Автор={existingRecipe.IdAuthor}");
                Console.WriteLine($"Дата создания: {existingRecipe.DateCreate}");
                Console.WriteLine($"Путь к изображению: {existingRecipe.ImagePath}");

                // Сохраняем дату создания из существующего рецепта
                recipe.DateCreate = existingRecipe.DateCreate;
                Console.WriteLine($"Установлена дата создания: {recipe.DateCreate}");

                // Обработка нового изображения
                if (imageFile != null && imageFile.Length > 0)
                {
                    Console.WriteLine($"Получен новый файл изображения: {imageFile.FileName}, размер: {imageFile.Length} байт");

                    // Удаляем старое изображение, если оно есть
                    if (!string.IsNullOrEmpty(existingRecipe.ImagePath))
                    {
                        string oldFilePath = Path.Combine(_webHostEnvironment.WebRootPath,
                            existingRecipe.ImagePath.TrimStart('/'));
                        Console.WriteLine($"Пытаемся удалить старое изображение: {oldFilePath}");

                        if (System.IO.File.Exists(oldFilePath))
                        {
                            System.IO.File.Delete(oldFilePath);
                            Console.WriteLine("Старое изображение удалено");
                        }
                        else
                        {
                            Console.WriteLine("Старое изображение не найдено");
                        }
                    }

                    // Сохраняем новое изображение
                    string fileName = Guid.NewGuid().ToString() + Path.GetExtension(imageFile.FileName);
                    string uploadPath = Path.Combine(_webHostEnvironment.WebRootPath, "images", "recipes");
                    Console.WriteLine($"Путь для загрузки: {uploadPath}");

                    if (!Directory.Exists(uploadPath))
                    {
                        Directory.CreateDirectory(uploadPath);
                        Console.WriteLine("Создана директория для загрузки");
                    }

                    string filePath = Path.Combine(uploadPath, fileName);
                    Console.WriteLine($"Полный путь к файлу: {filePath}");

                    using (var fileStream = new FileStream(filePath, FileMode.Create))
                    {
                        await imageFile.CopyToAsync(fileStream);
                        Console.WriteLine($"Файл сохранен, размер: {fileStream.Length} байт");
                    }

                    recipe.ImagePath = "/images/recipes/" + fileName;
                    Console.WriteLine($"Установлен новый путь к изображению: {recipe.ImagePath}");
                }
                else
                {
                    Console.WriteLine("Новое изображение не получено, сохраняем старое");
                    recipe.ImagePath = existingRecipe.ImagePath;
                    Console.WriteLine($"Старый путь к изображению: {recipe.ImagePath}");
                }

                // Обновляем рецепт в базе данных
                Console.WriteLine("Обновляем рецепт в БД...");
                _context.Update(recipe);

                Console.WriteLine("Сохраняем изменения в БД...");
                int changes = await _context.SaveChangesAsync();
                Console.WriteLine($"Сохранено изменений: {changes}");

                if (changes > 0)
                {
                    Console.WriteLine("Рецепт успешно обновлен!");
                    TempData["SuccessMessage"] = "Рецепт успешно обновлен!";
                }
                else
                {
                    Console.WriteLine("ВНИМАНИЕ: Изменения не были сохранены (changes = 0)");
                }

                return RedirectToAction("Index", "Adminn");
            }
            catch (DbUpdateConcurrencyException ex)
            {
                Console.WriteLine($"Ошибка конкурентного доступа: {ex.Message}");
                if (!RecipeExists(recipe.IdRecipe))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"ОШИБКА при сохранении: {ex.Message}");
                Console.WriteLine($"Стек вызовов: {ex.StackTrace}");
                if (ex.InnerException != null)
                {
                    Console.WriteLine($"Внутреннее исключение: {ex.InnerException.Message}");
                }

                ModelState.AddModelError("", "Произошла ошибка при сохранении: " + ex.Message);
            }

            // Если есть ошибки - возвращаемся на форму редактирования
            Console.WriteLine("Возвращаемся на форму редактирования из-за ошибок");
            ViewBag.Authors = _context.Authors.ToList();
            ViewBag.Categories = _context.Categories.ToList();

            return View("~/Views/Adminn/Edit.cshtml", recipe);
        }
        public IActionResult Delete(int id)
        {
            if (!IsAdmin())
            {
                return RedirectToAction("AccessDenied", "Account");
            }

            var recipe = _context.Recipes
                .Include(r => r.Author)
                .Include(r => r.Category)
                .FirstOrDefault(r => r.IdRecipe == id);

            if (recipe == null)
            {
                return NotFound();
            }

            return View("~/Views/Adminn/Delete.cshtml", recipe);
        }

        // POST: /Adminn/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            if (!IsAdmin())
            {
                return RedirectToAction("AccessDenied", "Account");
            }

            var recipe = await _context.Recipes.FindAsync(id);
            if (recipe != null)
            {
                // Удаляем файл изображения
                if (!string.IsNullOrEmpty(recipe.ImagePath))
                {
                    string filePath = Path.Combine(_webHostEnvironment.WebRootPath,
                        recipe.ImagePath.TrimStart('/'));
                    if (System.IO.File.Exists(filePath))
                    {
                        System.IO.File.Delete(filePath);
                    }
                }

                _context.Recipes.Remove(recipe);
                await _context.SaveChangesAsync();

                TempData["SuccessMessage"] = "Рецепт успешно удален!";
            }

            return RedirectToAction("Index", "Adminn");
        }

        private bool RecipeExists(int id)
        {
            return _context.Recipes.Any(e => e.IdRecipe == id);
        }
    }
}