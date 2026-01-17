using Microsoft.AspNetCore.Builder;
using DanaosProjectTest.MVC.Services;

namespace DanaosProjectTest.MVC.Api
{
    public static class StudentEndpoints
    {
        public static WebApplication MapStudentEndpoints(this WebApplication app)
        {
            // minimal API endpoints for data (return typed DTOs)
            app.MapGet("/api/students/averages", async (IStudentService svc) =>
            {
                var data = await svc.GetStudentsWithAveragesAsync();
                return Results.Ok(data);
            });

            app.MapGet("/api/courses/averages", async (IStudentService svc) =>
            {
                var data = await svc.GetAveragePerCourseAsync();
                return Results.Ok(data);
            });

            return app;
        }
    }
}
