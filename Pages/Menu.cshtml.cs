using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Http;

namespace FoodRest_Barud_New.Pages
{
    public class MenuModel : PageModel
    {
        // משתמש במחלקה המשותפת שהגדרנו ב-Cart
        public TempFoodItem[] FoodList { get; set; }

        public void OnGet()
        {
            // בתוך Menu.cshtml.cs:
            FoodList = new TempFoodItem[]
            {
    new TempFoodItem
    {
        ID = 1,
        Name = "המבורגר קלאסי מפנק",
        Price = 55,
        Description = "קציצת בקר 200 גרם בלחמנייה חמה עם ירקות טריים ורוטב הבית",
        Category = "בורגרים",
        ImageUrl = "https://images.unsplash.com/photo-1568901346375-23c9450c58cd"
    },
    new TempFoodItem
    {
        ID = 2,
        Name = "צ'יפס קריספי ענק",
        Price = 22,
        Description = "תפוחי אדמה איכותיים חתוכים דק, מטוגנים לוהטים ופריכים",
        Category = "תוספות",
        ImageUrl = "https://images.unsplash.com/photo-1573080496219-bb080dd4f877"
    },
    new TempFoodItem
    {
        ID = 3,
        Name = "קוקה קולה זירו",
        Price = 12,
        Description = "פחית צוננת של קוקה קולה זירו, מוגשת קר כקרח",
        Category = "שתייה קלה",
        ImageUrl = "https://images.unsplash.com/photo-1622483767028-3f66f32aef97"
    }
            };
        }
    }
}