using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Book.Models
{
    public class User
    {
        public int IdUser { get; set; }

        [Required(ErrorMessage = "Логин обязателен для заполнения")]
        [StringLength(50, ErrorMessage = "Логин не может быть длиннее 50 символов")]
        [MinLength(3, ErrorMessage = "Логин должен содержать минимум 3 символа")]
        public string Login { get; set; }

        [Required(ErrorMessage = "Пароль обязателен для заполнения")]
        [StringLength(50, ErrorMessage = "Пароль не может быть длиннее 50 символов")]
        [MinLength(6, ErrorMessage = "Пароль должен содержать минимум 6 символов")]
        public string Password { get; set; }

        [Required(ErrorMessage = "Email обязателен для заполнения")]
        [EmailAddress(ErrorMessage = "Введите корректный email адрес")]
        [StringLength(100, ErrorMessage = "Email не может быть длиннее 100 символов")]
        public string Email { get; set; }

        public DateTime DataReg { get; set; }
        public int IdRole { get; set; }

        public virtual Role? Role { get; set; }

  
        public virtual ICollection<Recipe>? Recipes { get; set; }

        public virtual ICollection<Favorite>? Favorites { get; set; }
    }
}