using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TP5.Data;
using TP5.Models;

namespace TP5.Controllers
{
    public class AccountController : Controller
    {
        private readonly ApplicationDbContext _context;

        private readonly UserManager<ApplicationUser> _userManager;

        public AccountController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context; 
            _userManager = userManager;
        }
        public IActionResult UserManagement()
        {
            //var users = _context.Users.ToList();
            var users = _userManager.Users.ToList();
            return View(users);
        }

        // Ajouter un film aux favoris
        [HttpPost]
        public async Task<IActionResult> AjouterFavori(Guid movieId)
        {
            var userId = _userManager.GetUserId(User);

            if (userId == null)
            {
                return Redirect("/Identity/Account/Login");
            }

            var exists = await _context.wishLists.AnyAsync(w => w.UserID == userId && w.MovieId == movieId);

            if (!exists)
            {
                var whishListItem = new WhishList
                {
                    Id = Guid.NewGuid(),
                    UserID = userId,
                    MovieId = movieId
                };

                _context.wishLists.Add(whishListItem);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Film ajouté aux favoris !";
            }
            else
            {
                TempData["ErrorMessage"] = "Ce film est déjà dans vos favoris.";
            }

            //return RedirectToAction("Index", "Movie");
            return RedirectToAction("WhishListPerUser", "Account");

        }

        // Afficher la liste des films favoris (Wishlist) pour l'utilisateur connecté
        public async Task<IActionResult> WhishListPerUser()
        {
            var currentUser = _userManager.GetUserId(User);
            if (currentUser == null)
            {
                return RedirectToAction("Login", "Account");
            }

            var whishList = await _context.wishLists
                .Where(w => w.UserID == currentUser)
                .Include(w => w.Movie) // Inclure les détails du film
                .ToListAsync();

            return View(whishList);
        }
    }
}
