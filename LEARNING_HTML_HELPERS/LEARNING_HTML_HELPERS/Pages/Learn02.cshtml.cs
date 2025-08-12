using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace LEARNING_HTML_HELPERS.Pages
{
    public class Learn02Model : PageModel
    {
        public Learn02Model():base()
        {
            Student = new();
        }

        //[BindProperty]
        public Models.Student Student { get; set; }
        public void OnGet(Models.Student student)
        {
        }

        public void OnPost(Models.Student student) 
        {

        }
    }
}
