using CoreMasterDetailsCRUD.Contracts;
using CoreMasterDetailsCRUD.Models;
using Microsoft.EntityFrameworkCore;

namespace CoreMasterDetailsCRUD.Service
{
    public class StudentRepository : IStudentRepository
    {
        private readonly CoreMasterDetailFahimDbContext _db;
        public StudentRepository( CoreMasterDetailFahimDbContext db)
        {
            _db = db;
        }
        public void AddModuleByStudentId(int id, List<Module> modules)
        {
            if (modules != null)
            {
                foreach (var m in modules)
                {
                    m.StudentId = id;
                    m.ModuleName = m.ModuleName;
                    m.Duration = m.Duration;
                    _db.Modules.Add(m);

                }
                _db.SaveChanges();
            }
        }

        public Student AddStudent(Student student)
        {
            _db.Students.Add(student);
            _db.SaveChanges();
            return student;
        }

        public void DeleteModuleByStudent(int id)
        {
            var modules = _db.Modules.Where(m=>m.StudentId == id).ToList();
            if (modules != null)
            {
                _db.RemoveRange(modules);
                _db.SaveChanges() ;
            }
        }

        public Student DeleteStudent(int id)
        {
            Student student = _db.Students.Find(id);
            if (student != null)
            {
                _db.Students.Remove(student);
                _db.SaveChanges() ;
            }
            return student;
        }

        public List<Course> GetCourses()
        {
            return _db.Courses.ToList();
        }

        public Student GetStudent(int id)
        {
            return _db.Students.Include(s => s.Course).Include(p => p.Modules).Where(s => s.StudentId == id).FirstOrDefault();
        }

        public IEnumerable<Student> GetStudents()
        {
            return _db.Students.Include(s=> s.Course).Include(s=>s.Modules).ToList();
        }

        public Student UpdateStudent(Student student)
        {
            _db.Entry(student).State = EntityState.Modified;
            _db.SaveChanges();
            return student;
        }
    }
}
