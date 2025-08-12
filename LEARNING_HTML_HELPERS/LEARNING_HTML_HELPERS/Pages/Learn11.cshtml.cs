using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace LEARNING_HTML_HELPERS.Pages
{
    public class Learn11Model : PageModel
    {
        public Learn11Model() : base()
        {
            Student = new();
        }

        public Models.Student Student { get; set; }

        public void OnGet()
        {
        }

        public void OnPost(Models.Student student)
        {
            if(!ModelState.IsValid)
            {
                return;
            }
        }
    }
}
