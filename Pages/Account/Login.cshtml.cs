using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http; // נחוץ בשביל להשתמש ב-Session (SetInt32, SetString)
using ServiceReference1; // חיבור לקוד ה-WCF הנוצר

namespace FoodRest_Barud_New.Pages.Account
{
    public class LoginModel : PageModel
    {
        [BindProperty]
        public InputModel Input { get; set; } = new InputModel();

        public class InputModel
        {
            [Required(ErrorMessage = "שם משתמש הוא שדה חובה")]
            [Display(Name = "שם משתמש")]
            public string Username { get; set; } = string.Empty;

            [Required(ErrorMessage = "סיסמה היא שדה חובה")]
            [DataType(DataType.Password)]
            [Display(Name = "סיסמה")]
            public string Password { get; set; } = string.Empty;
        }

        public void OnGet()
        {
            // טעינה ראשונית של הדף
        }

        public async Task<IActionResult> OnPostAsync()
        {
            // בדיקת וולידציה בסיסית של הטופס (שדות חובה וכדומה)
            if (!ModelState.IsValid)
            {
                return Page();
            }

            try
            {
                // התחברות לשרת ה-WCF
                using (var wcfClient = new Service1Client())
                {
                    // קריאה לפונקציית הלוגין האסינכרונית תוך שימוש ב-Input.Username ו-Input.Password
                    var loggedInUser = await wcfClient.UsersLoginAsync(Input.Username, Input.Password);

                    if (loggedInUser != null)
                    {
                        // שמירת הנתונים ב-Session (שימוש ב-Username לפי הדאטהבייס שלך)
                        HttpContext.Session.SetString("Username", loggedInUser.Username);

                        // העברה לדף התפריט (שים לב לבדוק אם הדף נמצא בתוך תיקיית Account, אם כן הנתיב הוא "/Menu" או "../Menu")
                        return RedirectToPage("/Menu");
                    }
                    else
                    {
                        // אם השרת החזיר null, זה אומר ששם המשתמש או הסיסמה שגויים
                        ModelState.AddModelError(string.Empty, "שם משתמש או סיסמה אינם נכונים.");
                        return Page();
                    }
                }
            }
            catch (System.Exception ex)
            {
                // טיפול בשגיאות תקשורת מול ה-WCF
                ModelState.AddModelError(string.Empty, $"שגיאת תקשורת מול השרת: {ex.Message}");
                return Page();
            }
        }
    }
}