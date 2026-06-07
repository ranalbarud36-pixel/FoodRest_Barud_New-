using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;
using System.Threading.Tasks;
// מוודא שאנחנו משתמשים ב-Namespace של קוד ה-WCF הנוצר
using ServiceReference1;

namespace FoodRest_Barud_New.Pages.Account
{
    public class RegisterModel : PageModel
    {
        // ה-BindProperty גורם ל-Razor Pages לקשר אוטומטית את נתוני הטופס למשתנה הזה ב-Post
        [BindProperty]
        public InputModel Input { get; set; } = new InputModel();

        // מחלקת עזר פנימית לניהול וולידציות הקלט בטופס (חשוב מאוד ל-5 יחידות!)
        public class InputModel
        {
            [Required(ErrorMessage = "שם מלא הוא שדה חובה")]
            [Display(Name = "שם מלא")]
            public string FullName { get; set; } = string.Empty;

            [Required(ErrorMessage = "כתובת אימייל היא שדה חובה")]
            [EmailAddress(ErrorMessage = "כתובת האימייל אינה תקינה")]
            [Display(Name = "אימייל")]
            public string Email { get; set; } = string.Empty;

            [Required(ErrorMessage = "סיסמה היא שדה חובה")]
            [StringLength(100, ErrorMessage = "השם {0} חייב להיות לפחות {2} תווים.", MinimumLength = 6)]
            [DataType(DataType.Password)]
            [Display(Name = "סיסמה")]
            public string Password { get; set; } = string.Empty;

            // שדות חובה לפי ישות ה-Users ב-WCF שלך (הוספנו ערכי ברירת מחדל כדי שההרשמה הראשונית תצליח)
            [Required(ErrorMessage = "שם משתמש הוא שדה חובה")]
            [Display(Name = "שם משתמש")]
            public string Username { get; set; } = string.Empty;

            [Required(ErrorMessage = "מספר טלפון הוא שדה חובה")]
            [Phone(ErrorMessage = "מספר הטלפון אינו תקין")]
            [Display(Name = "טלפון")]
            public string Phone { get; set; } = string.Empty;

            [Required(ErrorMessage = "נא לבחור מין")]
            [Display(Name = "מין")]
            public string Gender { get; set; } = "זכר"; // ברירת מחדל
        }

        public void OnGet()
        {
            // דף הטעינה הראשוני (GET) - משאירים ריק
        }

        public async Task<IActionResult> OnPostAsync()
        {
            // 1. בדיקה האם כל וולידציות הקלט בטופס עברו בהצלחה
            if (!ModelState.IsValid)
            {
                return Page();
            }

            try
            {
                // 2. יצירת קליינט לתקשורת מול ה-WCF Service
                // משתמש בקונפיגורציית ברירת המחדל שנוצרה בתוך ה-Generated Code שלך
                using (var wcfClient = new Service1Client())
                {
                    // 3. יצירת אובייקט מסוג Users והעתקת הנתונים שנקלטו מהטופס
                    var newUser = new Users
                    {
                        Name = Input.FullName,
                        Mail = Input.Email,
                        Password = Input.Password,
                        Username = Input.Username,
                        Phone = Input.Phone,
                        Gender = Input.Gender
                    };

                    // 4. קריאה אסינכרונית לפונקציית ה-Insert ב-WCF שמחזירה בוליאני (true/false)
                    bool isSaved = await wcfClient.UsersInsertAsync(newUser);

                    if (isSaved)
                    {
                        // אם נשמר בהצלחה, מעבירים את המשתמש לדף הבית או לדף התחברות
                        return RedirectToPage("/Index");
                    }
                    else
                    {
                        // אם ה-WCF החזיר false (למשל, בעיה לוגית בשרת או שהמשתמש כבר קיים ב-DB)
                        ModelState.AddModelError(string.Empty, "ההרשמה נכשלה. ייתכן ששם המשתמש או האימייל כבר קיימים במערכת.");
                        return Page();
                    }
                }
            }
            catch (System.Exception ex)
            {
                // תפיסת שגיאות תקשורת (למשל: אם ה-WCF Service לא מורץ ברקע)
                ModelState.AddModelError(string.Empty, $"שגיאת תקשורת מול השרת: {ex.Message}");
                return Page();
            }
        }
    }
}