using RedisDemo.API.Application.Domain;

namespace RedisDemo.API.Infrastructure
{
    public class CourseData
    {
        public List<Course> Courses { get; set; }

        public CourseData()
        {
            Courses =
            [
                new() { Id = 1, Name = "SQL Getting Started"},
                new() { Id = 2, Name = "SQL Deep Dive"},
                new() { Id = 3, Name = "Dapper Zero to Hero" },
                new() { Id = 4, Name = "ASP.NET Core Fundamentals" },
                new() { Id = 5, Name = "EF Core 9" }
            ];
        }
    }
}
