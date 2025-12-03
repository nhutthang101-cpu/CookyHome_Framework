using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using CookyHome_Framework.Models;

namespace CookyHome_Framework.Controllers
{
    public class HomeController : Controller
    {
        private CookyHomeDBContext db = new CookyHomeDBContext();

        public ActionResult Index()
        {
            var recipeList_From_SQL = db.Recipes.ToList();

            var viewModelList = recipeList_From_SQL.Select(r => new RecipeViewModel
            {
                Id = r.Id,
                Title = r.Title,
                Excerpt = r.Excerpt,
                ImageUrl = r.ImageUrl,
                Author = r.Author,
                PrepMinutes = r.PrepMinutes ?? 0,
                CookMinutes = r.CookMinutes ?? 0
            }).ToList();

            return View(viewModelList);
        }
    }
}