using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Book.Models
{
    public class Author
    {
        [Key]
        public int IdAuthor { get; set; }

        [Required(ErrorMessage = "Имя автора обязательно")]
        [StringLength(100, ErrorMessage = "Имя автора не должно превышать 100 символов")]
        [Display(Name = "Имя автора")]
        public string NameAuthor { get; set; }

        [StringLength(500, ErrorMessage = "Биография не должна превышать 500 символов")]
        [Display(Name = "Биография")]
        public string Biography { get; set; }

        public virtual ICollection<Recipe> Recipes { get; set; }
    }
}