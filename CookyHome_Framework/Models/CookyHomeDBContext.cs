using System;
using System.ComponentModel.DataAnnotations;
using System.Data.Entity;

namespace CookyHome_Framework.Models
{
    public class CookyHomeDBContext : DbContext
    {
        public CookyHomeDBContext() : base("name=CookyHomeDBContext")
        {
        }

        public DbSet<Recipe> Recipes { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<SavedRecipe> SavedRecipes { get; set; }
    }

    public class Recipe
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Excerpt { get; set; }
        public string ImageUrl { get; set; }
        public string Author { get; set; }
        public int? PrepMinutes { get; set; }
        public int? CookMinutes { get; set; }
        public string Ingredients { get; set; }
        public string Instructions { get; set; }
        public string Category { get; set; }
    }

    public class User
    {
        [Key]
        public int UserID { get; set; }

        [Required(ErrorMessage = "Email không được để trống")]
        public string Username { get; set; }

        [Required(ErrorMessage = "Mật khẩu không được để trống")]
        public string Password { get; set; }

        public DateTime? BirthDate { get; set; }
    }

    public class SavedRecipe
    {
        [Key]
        public int SaveID { get; set; }
        public int UserID { get; set; }
        public int RecipeID { get; set; }
    }
}