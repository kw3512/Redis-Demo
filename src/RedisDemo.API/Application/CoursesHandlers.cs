using RedisDemo.API.Application.Domain;
using RedisDemo.API.Application.Interfaces;

namespace RedisDemo.API.Application;
public static class CoursesHandlers
{
    public static IEnumerable<Course> GetCourses(ICourseService service)
    {
       return service.GetCourses();
    }

    public static Course? GetCouresById(int id, ICourseService service)
    {
       return service.GetCourse(id);
    }

    public static bool UpdateCourse(ICourseService service, Course course)
    {
        return service.UpdateCourse(course);
    }
}
