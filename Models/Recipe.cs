using Book.Models;
using System;
using System.Collections.Generic;

namespace Book.Models
{
    public class Recipe
    {
        public int IdRecipe { get; set; }
        public string TitleRecipe { get; set; }
        public string DecribeRecipe { get; set; }
        public string? ImagePath { get; set; }
        public DateTime DateCreate { get; set; }

    

        public int IdAuthor { get; set; }
        public int IdCategory { get; set; }
        public int IdUser { get; set; }

        public virtual Author? Author { get; set; }
        public virtual Category? Category { get; set; }
        public virtual User? User { get; set; }


        public virtual ICollection<Favorite>? Favorites { get; set; }
    }
}