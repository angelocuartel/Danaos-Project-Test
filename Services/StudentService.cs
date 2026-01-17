using System.Linq;
using DanaosProjectTest.MVC.Dtos;
using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Configuration;
using System.Threading;

namespace DanaosProjectTest.MVC.Services
{
    public class StudentService : IStudentService
    {
        private readonly string _cs;
        private readonly ILogger<StudentService> _logger;

        public StudentService(IConfiguration config, ILogger<StudentService> logger)
        {
            _logger = logger;
            _cs = config.GetConnectionString("DefaultConnection") ?? string.Empty;
            if (string.IsNullOrWhiteSpace(_cs))
            {
                _logger.LogError("Database connection string 'DefaultConnection' is missing or empty.");
                throw new InvalidOperationException("Connection string 'DefaultConnection' is not configured.");
            }
        }

        private SqlConnection GetConnection()
        {
            var conn = new SqlConnection(_cs);
            return conn;
        }

        public async Task<IReadOnlyList<StudentAverageDto>> GetStudentsWithAveragesAsync()
        {
            const string sql = @"
                                SELECT s.Name AS Name, AVG(g.Grade) AS AverageGrade
                                FROM dbo.Student s
                                LEFT JOIN dbo.Grades g ON s.Id = g.Student_Id
                                GROUP BY s.Name
                                ORDER BY s.Name";
            var result = await GetListAsync<StudentAverage>(sql);

            return result.Select(x => new StudentAverageDto(x.Name, x.AverageGrade ?? 0.0)).ToList();
        }

        public async Task<IReadOnlyList<CourseAverageDto>> GetAveragePerCourseAsync()
        {
            const string sql = @"
                                SELECT g.Course_Name AS CourseName, AVG(g.Grade) AS AverageGrade
                                FROM dbo.Grades g
                                GROUP BY g.Course_Name
                                ORDER BY g.Course_Name";
            var result = await GetListAsync<CourseAverage>(sql);

            return result.Select(x => new CourseAverageDto(x.CourseName, x.AverageGrade ?? 0.0)).ToList();
        }

        public async Task<IReadOnlyList<GradeDto>> GetAllGradesAsync()
        {
            const string sql = "SELECT Student_Id AS StudentId, Course_Id AS CourseId, Course_Name AS CourseName, Grade FROM dbo.Grades";
            var result = await GetListAsync<GradeDto>(sql);

            return result.ToList();
        }

        private async Task<IEnumerable<T>> GetListAsync<T>(string sql)
        {
            await using var conn = GetConnection();

            await conn.OpenAsync();

            try
            {
                var rows = await conn.QueryAsync<T>(sql);

                return rows.ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error executing SQL query");
                throw;
            }
        }

        // small internal DTOs used for Dapper mapping
        private sealed record StudentAverage(string Name, double? AverageGrade);
        private sealed record CourseAverage(string CourseName, double? AverageGrade);
    }
}
