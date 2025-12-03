using CookyHome_Framework.Models;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;

namespace CookyHome_Framework.Controllers
{
    public class RecipeController : Controller
    {
        private CookyHomeDBContext db = new CookyHomeDBContext();

        public ActionResult Index(string category)
        {
            ViewBag.Title = "Tất cả món ăn";
            var recipes = db.Recipes.AsQueryable();

            if (!string.IsNullOrEmpty(category))
            {
                recipes = recipes.Where(r => r.Category == category);
                ViewBag.CurrentCategory = category;
            }

            var viewModelList = recipes.ToList().Select(r => new RecipeViewModel
            {
                Id = r.Id,
                Title = r.Title,
                Excerpt = r.Excerpt,
                ImageUrl = r.ImageUrl,
                Author = r.Author,
                PrepMinutes = r.PrepMinutes ?? 0,
                CookMinutes = r.CookMinutes ?? 0,
            }).ToList();

            ViewBag.Categories = db.Recipes.Select(r => r.Category).Distinct().ToList();

            return View(viewModelList);
        }

        public ActionResult Browse(string category)
        {
            var keywordsList = new List<KeywordViewModel>
            {
                new KeywordViewModel { Name = "Bánh mì", ImageUrl = "~/anh/banh.jpg", SearchTerm = "bánh mì" },
                new KeywordViewModel { Name = "Thịt", ImageUrl = "~/anh/thit.jpg", SearchTerm = "thịt" },
                new KeywordViewModel { Name = "Bún", ImageUrl = "~/anh/bun2.jpg", SearchTerm = "bún" },
                new KeywordViewModel { Name = "Cà ri", ImageUrl = "~/anh/ca ri.jpg", SearchTerm = "Cà ri" },
                new KeywordViewModel { Name = "Nộm", ImageUrl = "~/anh/nom.jpg", SearchTerm = "Nộm" },
                new KeywordViewModel { Name = "Thịt gà", ImageUrl = "~/anh/thitga.jpg", SearchTerm = "Thịt gà" }
            };

            ViewBag.Categories = db.Recipes
                                    .Select(r => r.Category)
                                    .Where(c => c != null && c != "")
                                    .Distinct()
                                    .ToList();
            ViewBag.CurrentCategory = category;

            var query = db.Recipes.AsQueryable();

            if (!string.IsNullOrEmpty(category))
            {
                query = query.Where(r => r.Category == category);
            }

            var recipeList = query.ToList().Select(r => new RecipeViewModel
            {
                Id = r.Id,
                Title = r.Title,
                Excerpt = r.Excerpt,
                ImageUrl = r.ImageUrl,
                Author = r.Author,
                PrepMinutes = r.PrepMinutes ?? 0,
                CookMinutes = r.CookMinutes ?? 0
            }).ToList();

            var viewModel = new BrowseViewModel
            {
                Keywords = keywordsList,
                Recipes = recipeList
            };

            return View(viewModel);
        }

        public ActionResult Search(string keyword)
        {
            ViewBag.Keyword = keyword;

            if (string.IsNullOrEmpty(keyword))
            {
                return View(new List<RecipeViewModel>());
            }

            var results = db.Recipes
                             .Where(r => r.Title.Contains(keyword) ||
                                         r.Excerpt.Contains(keyword) ||
                                         r.Ingredients.Contains(keyword))
                             .ToList();

            var viewModelList = results.Select(r => new RecipeViewModel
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

        public ActionResult Details(int id)
        {
            var recipe = db.Recipes.FirstOrDefault(r => r.Id == id);

            if (recipe == null)
            {
                return HttpNotFound();
            }

            return View(recipe);
        }

        public ActionResult SaveRecipe(int id)
        {
            if (Session["UserID"] == null) return RedirectToAction("Login", "Account");

            int userId = (int)Session["UserID"];
            var check = db.SavedRecipes.FirstOrDefault(x => x.UserID == userId && x.RecipeID == id);

            if (check == null)
            {
                var newSave = new SavedRecipe { UserID = userId, RecipeID = id };
                db.SavedRecipes.Add(newSave);
                db.SaveChanges();
                TempData["SuccessMessage"] = "Đã thả tim món này! ❤️";
            }
            else
            {
                TempData["SuccessMessage"] = "Bạn đã lưu món này rồi! 😉";
            }

            return RedirectToAction("Details", new { id = id });
        }

        public ActionResult MyRecipes()
        {
            if (Session["UserID"] == null) return RedirectToAction("Login", "Account");

            int userId = (int)Session["UserID"];

            var savedRecipeIds = db.SavedRecipes
                                   .Where(s => s.UserID == userId)
                                   .Select(s => s.RecipeID)
                                   .ToList();

            var myRecipes = db.Recipes
                              .Where(r => savedRecipeIds.Contains(r.Id))
                              .ToList();

            var viewModelList = myRecipes.Select(r => new RecipeViewModel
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