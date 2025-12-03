using System.Collections.Generic;

namespace CookyHome_Framework.Models
{
    public class BrowseViewModel
    {
        public List<KeywordViewModel> Keywords { get; set; }
        public List<RecipeViewModel> Recipes { get; set; }
    }
}