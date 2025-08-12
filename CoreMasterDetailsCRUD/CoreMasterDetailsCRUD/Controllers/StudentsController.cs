using CoreMasterDetailsCRUD.Contracts;
using CoreMasterDetailsCRUD.Models;
using CoreMasterDetailsCRUD.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace CoreMasterDetailsCRUD.Controllers
{
    public class StudentsController : Controller
    {
        private readonly IStudentRepository _repo;
        private readonly IWebHostEnvironment _web; //eta newa hoyeche wwwroot er majhe jawar jonno. Okhane image folder a jeno reach kora jay
        public StudentsController(IStudentRepository repo, IWebHostEnvironment web)
        {
            _repo = repo;
            _web = web;
        }
        public IActionResult Index()
        {
            var students = _repo.GetStudents();
            return View(students);
        }
        [HttpGet]
        public IActionResult Create()
        {
            StudentViewModel student = new StudentViewModel();
            student.Courses = _repo.GetCourses().ToList();
            return View(student);
        }
        [HttpPost]
        public IActionResult Create(StudentViewModel vObj)
        {
            string ImageFile = GetFileName(vObj.ProfileFile);
            Student student = new Student()
            {
                StudentName = vObj.StudentName,
                AdmissionDate = vObj.AdmissionDate,
                MobileNo = vObj.MobileNo,
                IsEnrolled = vObj.IsEnrolled,
                ImageUrl = ImageFile,
                CourseId = vObj.CourseId,
                RegistrationFee = vObj.RegistrationFee,
                Modules = vObj.Modules
            };
            _repo.AddStudent(student);
            return RedirectToAction("Index");
        }

        private string GetFileName(IFormFile profileFile)
        {
            string fileName = "";
            if (profileFile != null)
            {
                string uploadFolder = Path.Combine(_web.WebRootPath, "images");
                fileName = Guid.NewGuid().ToString() + "_"+profileFile.FileName;
                string filePath = Path.Combine(uploadFolder, fileName);
                using (var fileStream = new FileStream(filePath,FileMode.Create))
                {
                    profileFile.CopyTo(fileStream);
                }
            }
            return fileName;
        }
        public IActionResult Delete(int id)
        {  
            _repo.DeleteStudent(id);
            return RedirectToAction("Index");
        }
        [HttpGet]
        public IActionResult Edit(int id)
        {
            Student obj = _repo.GetStudent(id);
            StudentViewModel vobj = new StudentViewModel();
            if (obj != null)
            {
                vobj.StudentId = obj.StudentId;
                vobj.StudentName = obj.StudentName;
                vobj.AdmissionDate = obj.AdmissionDate;
                vobj.MobileNo = obj.MobileNo;
                vobj.IsEnrolled = obj.IsEnrolled;
                vobj.ImageUrl = obj.ImageUrl;
                vobj.RegistrationFee = obj.RegistrationFee;
                vobj.Modules = obj.Modules;
                vobj.Courses = _repo.GetCourses().ToList();
                vobj.CourseId = obj.CourseId;
            }
            vobj.Courses = _repo.GetCourses().ToList();
            return View(vobj);
        }
        [HttpPost]
        public IActionResult Edit(StudentViewModel vObj, string OldImageUrl)
        {
            string ImgFile = "";
            if (vObj.ProfileFile != null)
            {
                ImgFile = GetFileName(vObj.ProfileFile);
            }
            else
            {
                ImgFile = OldImageUrl;
            }
            Student student = new Student()
            {
                StudentId = vObj.StudentId,
                StudentName = vObj.StudentName,
                AdmissionDate = vObj.AdmissionDate,
                MobileNo = vObj.MobileNo,
                IsEnrolled = vObj.IsEnrolled,
                ImageUrl = ImgFile,
                CourseId = vObj.CourseId,
                RegistrationFee = vObj.RegistrationFee,
                Modules = vObj.Modules
            };
            
            _repo.DeleteModuleByStudent(student.StudentId);
            _repo.AddModuleByStudentId(student.StudentId,vObj.Modules.ToList());
            _repo.UpdateStudent(student);
            return RedirectToAction("Index");
        }

    }
}
