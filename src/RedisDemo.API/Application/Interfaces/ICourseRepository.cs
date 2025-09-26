using RedisDemo.API.Application.Domain;

namespace RedisDemo.API.Application.Interfaces
{
    public interface ICourseRepository
    {
        Course? GetCourse(int id);
        IEnumerable<Course> GetCourses();
        bool UpdateCourse(Course course);
    }
}