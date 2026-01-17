using DanaosProjectTest.MVC.Dtos;

namespace DanaosProjectTest.MVC.Services
{
    public interface IStudentService
    {
        // returns student name and average grade
        Task<IReadOnlyList<StudentAverageDto>> GetStudentsWithAveragesAsync();

        // returns average grade per course
        Task<IReadOnlyList<CourseAverageDto>> GetAveragePerCourseAsync();

        // returns full raw data if needed
        Task<IReadOnlyList<GradeDto>> GetAllGradesAsync();
    }
}