namespace Book.Models
{
    public static class UserRoles
    {
        public const string Admin = "Admin";
        public const string User = "User";

     
        public static class RoleIds
        {
            public const int Admin = 1;
          
            public const int User = 3;
        }

      
        public static class Permissions
        {
           
            public static class UserPermissions
            {
                public const string ViewOwnRecipes = "Может просматривать только свои рецепты";
                public const string FilterRecipes = "Может фильтровать свои рецепты";
                public const string SortRecipes = "Может сортировать свои рецепты";
                public const string SearchRecipes = "Может искать в своих рецептах";
                public const string AddToFavorites = "Может добавлять в избранное";
                public const string Comment = "Может оставлять комментарии";
            }


          
            public static class AdminPermissions
            {
                public const string ViewAllRecipes = "Может просматривать все рецепты";
                public const string FilterAllRecipes = "Может фильтровать все рецепты";
                public const string SortAllRecipes = "Может сортировать все рецепты";
                public const string SearchAllRecipes = "Может искать во всех рецептах";
                public const string EditRecipes = "Может редактировать любые рецепты";
                public const string DeleteRecipes = "Может удалять любые рецепты";
                public const string ManageUsers = "Может управлять пользователями";
                public const string ManageRoles = "Может управлять ролями";
                public const string ManageCategories = "Может управлять категориями";
                public const string ManageAuthors = "Может управлять авторами";
            }
        }
    }
}