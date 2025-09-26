using RedisDemo.API.Application;

namespace RedisDemo.API.Infrastructure;

public static class EndpointRouteBuilderExtension
{
    public static void RegisterCouresEndpoints (this IEndpointRouteBuilder app)
    {
        var coursesEndpoints = app.MapGroup("/courses");
        var courseWithIdEndpoints = coursesEndpoints.MapGroup("/{id:int}");

        coursesEndpoints.MapGet("", CoursesHandlers.GetCourses);
        courseWithIdEndpoints.MapGet("", CoursesHandlers.GetCouresById);
        courseWithIdEndpoints.MapPut("", CoursesHandlers.UpdateCourse);
    }
}
