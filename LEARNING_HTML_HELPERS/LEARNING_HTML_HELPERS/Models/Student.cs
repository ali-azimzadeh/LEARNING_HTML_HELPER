using System.ComponentModel.DataAnnotations;

namespace LEARNING_HTML_HELPERS.Models;

public enum Gender : int
{
    Male = 0,
    Female = 1,
}
public class Student
{
    public Student() : base()
    {

    }

    [Display(Name = "Student Id")]
    public int StudentId { get; set; }

    [Display(Name = "Student Name")]
    //[Required]
    [Required(ErrorMessage = "this field is required!")]
    public string StudentName { get; set; }

    [Range(minimum:7,maximum:18,
        ErrorMessage ="Valid rage for age between {1} and {2}")]
    public int Age { get; set; }

    [Display(Name = "Is Newly Enrolled")]
    public bool IsNewlyEnrolled { get; set; }

    [Display(Name = "Gender")]
    public Gender Gender { get; set; }

    [Display(Name = "Address")]
    public string Address { get; set; }

    [Display(Name = "Married Status")]
    public string Married { get; set; }

}
