using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace LEARNING_HTML_HELPERS.Pages
{
    public class Learn05Model : PageModel
    {
        public Learn05Model() : base()
        {
            Student = new();
        }

        public Models.Student Student { get; set; }

        public void OnGet()
        {
        }

        public void OnPost(Models.Student student)
        {
        }
    }
}
