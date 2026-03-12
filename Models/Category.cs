using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Book.Models
{
    public class Category
    {
        [Key]
        public int IdCategory { get; set; }

        [Required(ErrorMessage = "Название категории обязательно")]
        [StringLength(50, ErrorMessage = "Название категории не должно превышать 50 символов")]
        [Display(Name = "Название категории")]
        public string NameCategory { get; set; }

        [StringLength(200, ErrorMessage = "Описание не должно превышать 200 символов")]
        [Display(Name = "Описание категории")]
        public string Description { get; set; }

        // Навигационное свойство
        public virtual ICollection<Recipe> Recipes { get; set; }
    }
}