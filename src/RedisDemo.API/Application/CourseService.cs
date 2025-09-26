using RedisDemo.API.Application.Constants;
using RedisDemo.API.Application.Domain;
using RedisDemo.API.Application.Interfaces;

namespace RedisDemo.API.Appliation;
public class CourseService(ICourseRepository _courseRepository, ICacheService _cacheService) : ICourseService
{
    public IEnumerable<Course> GetCourses()
    {
        var courses = _cacheService.GetData<IEnumerable<Course>>(CourseContants.COURSES_KEY);
        if (courses is null)
        {
            courses = _courseRepository.GetCourses();
            _cacheService.SetData(CourseContants.COURSES_KEY, courses);
        }

        return courses;
    }

    public Course? GetCourse(int id)
    {
        var course = _cacheService.GetData<Course?>(CourseContants.COURSE_PREFIX_KEY +  id);
        if(course is null)
        {
            course = _courseRepository.GetCourse(id);
            _cacheService.SetData(CourseContants.COURSE_PREFIX_KEY + id, course);
        }

        return course;
    }

    public bool UpdateCourse(Course course)
    {
       var isSuccess = _courseRepository.UpdateCourse(course);
        if (isSuccess)
        {
            _cacheService.DeleteData<Course>(CourseContants.COURSE_PREFIX_KEY + course.Id);
        }

        return isSuccess;
    }
}
