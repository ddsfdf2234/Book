using Book.Models;
using System;
using System.Linq;

namespace Book.Data
{
    public static class DbInitializer
    {
        public static void Initialize(ApplicationDbContext context)
        {
            context.Database.EnsureCreated();

        
            if (!context.Roles.Any())
            {
                var roles = new Role[]
                {
                    new Role {  NameRole = "Admin", Description = "Администратор системы" },
                    new Role { NameRole = "User", Description = "Обычный пользователь" }
                };

                foreach (var r in roles)
                {
                    context.Roles.Add(r);
                }
                context.SaveChanges();
            }

            if (!context.Users.Any())
            {
                var users = new User[]
                {
                    new User
                    {
                        Login = "admin",
                        Password = "Admin123!",
                        Email = "admin@book.com",
                        DataReg = DateTime.Now,
                        IdRole = 1
                    },
                    new User
                    {
                        Login = "user",
                        Password = "User123!",
                        Email = "user@book.com",
                        DataReg = DateTime.Now,
                        IdRole = 2
                    }
                };

                foreach (var u in users)
                {
                    context.Users.Add(u);
                }
                context.SaveChanges();
            }

            
            if (!context.Categories.Any())
            {
                var categories = new Category[]
                {
                    new Category { NameCategory = "Салаты", Description = "Холодные и горячие салаты" },
                    new Category { NameCategory = "Десерты", Description = "Сладкие блюда" },
                    new Category { NameCategory = "Супы", Description = "Первые блюда" },
                    new Category { NameCategory = "Выпечка", Description = "Пироги, булочки" },
                    new Category { NameCategory = "Напитки", Description = "Коктейли, компоты" },
                    new Category { NameCategory = "Вторые блюда", Description = "Горячие блюда" }
                };

                foreach (var c in categories)
                {
                    context.Categories.Add(c);
                }
                context.SaveChanges();
            }

   
            if (!context.Authors.Any())
            {
                var authors = new Author[]
                {
                    new Author { NameAuthor = "Иванов Иван", Biography = "Шеф-повар" },
                    new Author { NameAuthor = "Петрова Мария", Biography = "Кулинарный блогер" },
                    new Author { NameAuthor = "Сидоров Алексей", Biography = "Домашний кулинар" }
                };

                foreach (var a in authors)
                {
                    context.Authors.Add(a);
                }
                context.SaveChanges();
            }

       
            if (!context.Recipes.Any())
            {
                var admin = context.Users.FirstOrDefault(u => u.Login == "admin");
                var user = context.Users.FirstOrDefault(u => u.Login == "user");

                var recipes = new Recipe[]
                {

                    new Recipe
                    {
                        TitleRecipe = "Салат",
                        DecribeRecipe = "Салат диетический с рикоттой и курицей",
                        ImagePath = "/images/recipes/salad.jpg",
                        DateCreate = DateTime.Now,
                        IdAuthor = 2,
                        IdCategory = 1, 
                        IdUser = user?.IdUser ?? 2
                    },
                   new Recipe
                   {
                       TitleRecipe = "Пудинг",
                       DecribeRecipe = "Творожный пудинг с ягодами",
                       ImagePath = "/images/recipes/pudd.jpg",
                       DateCreate = DateTime.Now,
                       IdAuthor = 3,
                       IdCategory = 2, 
                       IdUser = user?.IdUser ?? 2
                   }
                };

                foreach (var r in recipes)
                {
                    context.Recipes.Add(r);
                }
                context.SaveChanges();
            }
        }
    }
}

