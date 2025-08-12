using System.ComponentModel.DataAnnotations;

namespace CoreMasterDetailsCRUD.Models.ViewModels
{
    public class StudentViewModel
    {
        public int StudentId { get; set; }
        [Display(Name = "Student Name")]
        public string StudentName { get; set; } = null!;
        [Display(Name = "Admission Date"), DataType(DataType.Date)]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:yyyy-MM-dd}")]
        public DateTime AdmissionDate { get; set; }
        public string MobileNo { get; set; } = null!;
        public bool IsEnrolled { get; set; }
        public string? ImageUrl { get; set; }
        [Display(Name = "Course")]
        public int CourseId { get; set; }
        public decimal RegistrationFee { get; set; }
        public virtual Course Course { get; set; } = null!;
        public int ModuleId { get; set; }
        public string ModuleName { get; set; } = null!;
        public int Duration { get; set; }
        public virtual Student? Student { get; set; }
        public string CourseName { get; set; } = null!;
        public virtual ICollection<Student> Students { get; set; } = new List<Student>();
        public virtual ICollection<Module> Modules { get; set; } = new List<Module>();
        public  List<Course> Courses { get; set; } = new List<Course>();
        [Display(Name ="Upload Picture")]
        public IFormFile ProfileFile { get; set; } = null!;
    }
}
