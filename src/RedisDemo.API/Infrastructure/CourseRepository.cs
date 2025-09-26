using RedisDemo.API.Application.Domain;
using RedisDemo.API.Application.Interfaces;

namespace RedisDemo.API.Infrastructure
{
    public class CourseRepository : ICourseRepository
    {
        private readonly CourseData _courseData = new();

        public IEnumerable<Course> GetCourses()
        {
            return _courseData.Courses;
        }

        public Course? GetCourse(int id)
        {
            var course = _courseData.Courses.Find(x => x.Id == id);
            return course;
        }

        public bool UpdateCourse(Course course)
        {
            var existingCourse = _courseData.Courses.Find(x => x.Id == course.Id);

            if (existingCourse is null)
                return false;

            var oldName = existingCourse.Name;
            existingCourse.Name = course.Name;
            Console.WriteLine($"Course name updated from {oldName} to {course.Name}");
            return true;
        }
    }
}
