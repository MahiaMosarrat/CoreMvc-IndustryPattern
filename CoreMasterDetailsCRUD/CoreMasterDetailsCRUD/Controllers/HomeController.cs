using CoreMasterDetailsCRUD.Models;
using CoreMasterDetailsCRUD.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace CoreMasterDetailsCRUD.Controllers
{
    public class HomeController : Controller
    {
        private readonly CoreMasterDetailFahimDbContext _db;
        public HomeController(CoreMasterDetailFahimDbContext db)
        {
            _db = db;
        }
        public IActionResult Index()
        {
            var data = _db.Students
        .Join(_db.Courses,
            student => student.CourseId,
            course => course.CourseId,
            (student, course) => new { Student = student, Course = course })
        .ToList();
            if (data.Count>0)
            {
                var min = data.Min(s => s.Student.RegistrationFee);
                var max = data.Max(s => s.Student.RegistrationFee);
                var sum = data.Sum(s => s.Student.RegistrationFee);
                var avg = data.Average(s => s.Student.RegistrationFee);
                var count = data.Count();

                var groupByResult = data
                    .GroupBy(s => new { s.Student.CourseId, s.Course.CourseName }).Select(c => new GroupByViewModel
                    {
                        CourseId = c.Key.CourseId,
                        CourseName = c.Key.CourseName,
                        MaxValue = c.Max(s => s.Student.RegistrationFee),
                        MinValue = c.Min(s => s.Student.RegistrationFee),
                        SumValue = c.Sum(s => s.Student.RegistrationFee),
                        AvgValue = c.Average(s => s.Student.RegistrationFee),
                        Count = c.Count()
                    }).ToList();

                var aggregateViewModel = new AggregrateViewModel
                {
                    MinValue = min,
                    MaxValue = max,
                    SumValue = sum,
                    AvgValue = avg,
                    GroupByResult = groupByResult
                };
                return View(aggregateViewModel);
            }
           return View();
        }
    }
}
