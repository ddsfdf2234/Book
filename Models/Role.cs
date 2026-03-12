using System.ComponentModel.DataAnnotations;

namespace Book.Models
{
    public class Role
    {
        [Key]
        public int IdRole { get; set; }

        [Required]
        [StringLength(50)]
        public string NameRole { get; set; }

        [StringLength(200)]
        public string Description { get; set; }

 
        public virtual ICollection<User> Users { get; set; } = new List<User>();
    }
}