namespace CookyHome_Framework.Models
{
    public class RecipeViewModel
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Excerpt { get; set; }
        public string ImageUrl { get; set; }
        public string Author { get; set; }
        public int PrepMinutes { get; set; }
        public int CookMinutes { get; set; }
    }
}
