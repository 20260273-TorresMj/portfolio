using Npgsql;
using Portfolio.Data;
using Portfolio.Models;
using Portfolio.Models.ViewModels;

namespace Portfolio.Repositories;

public class CourseRepository : ICourseRepository
{
    private readonly Db _db;
    public CourseRepository(Db db) => _db = db;

    public async Task<List<CourseModel>> GetAllAsync()
    {
        const string sql = """
            SELECT course_id, code, title, description, semester, year_taken
            FROM portfolio.course ORDER BY year_taken DESC, code;
            """;
        var list = new List<CourseModel>();
        await using var conn = _db.Open();
        await using var cmd = new NpgsqlCommand(sql, conn);
        await using var r = await cmd.ExecuteReaderAsync();
        while (await r.ReadAsync())
            list.Add(new CourseModel
            {
                CourseId = r.GetInt32(0),
                Code = r.GetString(1),
                Title = r.GetString(2),
                Description = r.IsDBNull(3) ? null : r.GetString(3),
                Semester = r.GetString(4),
                YearTaken = r.GetInt32(5)
            });
        return list;
    }

    public async Task<CourseModel?> GetByIdAsync(int id)
    {
        const string sql = """
            SELECT course_id, code, title, description, semester, year_taken
            FROM portfolio.course WHERE course_id = @id;
            """;
        await using var conn = _db.Open();
        await using var cmd = new NpgsqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("id", id);
        await using var r = await cmd.ExecuteReaderAsync();
        if (!await r.ReadAsync()) return null;
        return new CourseModel
        {
            CourseId = r.GetInt32(0),
            Code = r.GetString(1),
            Title = r.GetString(2),
            Description = r.IsDBNull(3) ? null : r.GetString(3),
            Semester = r.GetString(4),
            YearTaken = r.GetInt32(5)
        };
    }

    public async Task<int> CreateAsync(CourseFormVm vm)
    {
        const string sql = """
            INSERT INTO portfolio.course (code, title, description, semester, year_taken)
            VALUES (@c, @t, @d, @s, @y) RETURNING course_id;
            """;
        await using var conn = _db.Open();
        await using var cmd = new NpgsqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("c", vm.Code.Trim().ToUpper());
        cmd.Parameters.AddWithValue("t", vm.Title.Trim());
        cmd.Parameters.AddWithValue("d", (object?)vm.Description ?? DBNull.Value);
        cmd.Parameters.AddWithValue("s", vm.Semester);
        cmd.Parameters.AddWithValue("y", vm.YearTaken);
        return (int)(await cmd.ExecuteScalarAsync())!;
    }

    public async Task UpdateAsync(CourseFormVm vm)
    {
        const string sql = """
            UPDATE portfolio.course
            SET code=@c, title=@t, description=@d, semester=@s, year_taken=@y
            WHERE course_id=@id;
            """;
        await using var conn = _db.Open();
        await using var cmd = new NpgsqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("id", vm.CourseId);
        cmd.Parameters.AddWithValue("c", vm.Code.Trim().ToUpper());
        cmd.Parameters.AddWithValue("t", vm.Title.Trim());
        cmd.Parameters.AddWithValue("d", (object?)vm.Description ?? DBNull.Value);
        cmd.Parameters.AddWithValue("s", vm.Semester);
        cmd.Parameters.AddWithValue("y", vm.YearTaken);
        await cmd.ExecuteNonQueryAsync();
    }

    public async Task DeleteAsync(int id)
    {
        await using var conn = _db.Open();
        await using var cmd = new NpgsqlCommand(
            "DELETE FROM portfolio.course WHERE course_id=@id;", conn);
        cmd.Parameters.AddWithValue("id", id);
        await cmd.ExecuteNonQueryAsync();
    }
}