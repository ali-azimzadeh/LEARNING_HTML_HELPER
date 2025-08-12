using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace LEARNING_HTML_HELPERS.Pages
{
    public class Learn10Model : PageModel
    {
        public Learn10Model() : base()
        {
            
        }

        public Models.Student Student { get; set; }

        public void OnGet()
        {
            Student = new()
            {
                StudentId = 100,
                StudentName = "Sara Ahmadi",
                Age = 32,
                Gender = Models.Gender.Female,
                IsNewlyEnrolled = true,
                Married = "Single",
                Address = "Iran..."
            };

        }

    }
}
