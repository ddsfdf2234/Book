using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Book.Models
{
    public class Favorite
    {
        [Key]
        public int IdFavorite { get; set; }

        [Required]
        public int IdUser { get; set; }

        [ForeignKey("IdUser")]
        public User? User { get; set; }

        [Required]
        public int IdRecipe { get; set; }

        [ForeignKey("IdRecipe")]
        public Recipe? Recipe { get; set; }
    }
}