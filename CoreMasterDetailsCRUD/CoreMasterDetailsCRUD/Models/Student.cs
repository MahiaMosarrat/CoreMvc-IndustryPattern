using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace CoreMasterDetailsCRUD.Models;

public partial class Student
{
    public int StudentId { get; set; }
    [Display(Name = "Student Name")]
    public string StudentName { get; set; } = null!;
    [Display(Name = "Admission Date"), DataType(DataType.Date)]
    [DisplayFormat(ApplyFormatInEditMode =true,DataFormatString ="{0:yyyy-MM-dd}")]
    public DateTime AdmissionDate { get; set; }

    public string MobileNo { get; set; } = null!;

    public bool IsEnrolled { get; set; }

    public string? ImageUrl { get; set; }

    public int CourseId { get; set; }
    public decimal RegistrationFee { get; set; }

    public virtual Course Course { get; set; } = null!;

    public virtual ICollection<Module> Modules { get; set; } = new List<Module>();
}
