using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace FoodRest_Barud_New.Pages.Account
{
    public class LogoutModel : PageModel
    {
        public IActionResult OnGet()
        {
            HttpContext.Session.Remove("Username"); // מסיר ספציפית את המשתמש
            HttpContext.Session.Clear(); // מנקה הכל

            // מוסיף הודעה לשרת שהמשתמש יצא
            return RedirectToPage("/Index");
        }
    }
}