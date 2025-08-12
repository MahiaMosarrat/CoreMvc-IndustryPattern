using Microsoft.EntityFrameworkCore;

namespace CoreMasterDetailsCRUD.Models
{
    public static class ModelBuilderExtension
    {
        public static void Seed(this ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Course>().HasData(
                new Course { CourseId = 8, CourseName = "C#" },
                new Course { CourseId = 9, CourseName = "J2EE" },
                new Course { CourseId = 10, CourseName = "NT" }
                );
        }
    }
}
