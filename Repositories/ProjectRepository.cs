using Npgsql;
using Portfolio.Data;
using Portfolio.Models;
using Portfolio.Models.ViewModels;
using System.Text.RegularExpressions;

namespace Portfolio.Repositories;

public class ProjectRepository
{
    private readonly Db _db;
    private static readonly Regex UrlRx = new(@"^https?://", RegexOptions.Compiled);

    public ProjectRepository(Db db) => _db = db;

    public async Task<List<Project>> GetByCourseAsync(int courseId)
    {
        const string sql = """
            SELECT p.project_id, p.course_id, p.title, p.description, p.video_url, p.created_on, c.code
            FROM portfolio.project p
            JOIN portfolio.course c ON c.course_id = p.course_id
            WHERE p.course_id = @id
            ORDER BY p.created_on DESC, p.project_id DESC;
            """;
        var list = new List<Project>();
        await using var conn = _db.Open();
        await using var cmd = new NpgsqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("id", courseId);
        await using var r = await cmd.ExecuteReaderAsync();
        while (await r.ReadAsync())
            list.Add(new Project
            {
                ProjectId = r.GetInt32(0),
                CourseId = r.GetInt32(1),
                Title = r.GetString(2),
                Description = r.IsDBNull(3) ? null : r.GetString(3),
                VideoUrl = r.IsDBNull(4) ? null : r.GetString(4),
                CreatedOn = r.GetDateTime(5),
                CourseCode = r.GetString(6)
            });
        return list;
    }

    public async Task<Project?> GetByIdAsync(int id)
    {
        const string sql = """
            SELECT p.project_id, p.course_id, p.title, p.description, p.video_url, p.created_on, c.code
            FROM portfolio.project p
            JOIN portfolio.course c ON c.course_id = p.course_id
            WHERE p.project_id = @id;
            """;
        await using var conn = _db.Open();
        await using var cmd = new NpgsqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("id", id);
        await using var r = await cmd.ExecuteReaderAsync();
        if (!await r.ReadAsync()) return null;
        return new Project
        {
            ProjectId = r.GetInt32(0),
            CourseId = r.GetInt32(1),
            Title = r.GetString(2),
            Description = r.IsDBNull(3) ? null : r.GetString(3),
            VideoUrl = r.IsDBNull(4) ? null : r.GetString(4),
            CreatedOn = r.GetDateTime(5),
            CourseCode = r.GetString(6)
        };
    }

    public async Task<int> CreateWithImagesAsync(ProjectFormVm vm)
    {
        var urls = ParseImageUrls(vm.ImageUrls);
        await using var conn = _db.Open();
        await using var tx = await conn.BeginTransactionAsync();
        try
        {
            const string sql = """
                INSERT INTO portfolio.project (course_id, title, description, video_url)
                VALUES (@cid, @t, @d, @v) RETURNING project_id;
                """;
            await using var cmd = new NpgsqlCommand(sql, conn, tx);
            cmd.Parameters.AddWithValue("cid", vm.CourseId);
            cmd.Parameters.AddWithValue("t", vm.Title.Trim());
            cmd.Parameters.AddWithValue("d", (object?)vm.Description ?? DBNull.Value);
            cmd.Parameters.AddWithValue("v", (object?)vm.VideoUrl ?? DBNull.Value);
            var projectId = (int)(await cmd.ExecuteScalarAsync())!;

            for (int i = 0; i < urls.Count; i++)
            {
                const string imgSql = """
                    INSERT INTO portfolio.project_image (project_id, image_url, sort_order)
                    VALUES (@p, @u, @s);
                    """;
                await using var ic = new NpgsqlCommand(imgSql, conn, tx);
                ic.Parameters.AddWithValue("p", projectId);
                ic.Parameters.AddWithValue("u", urls[i]);
                ic.Parameters.AddWithValue("s", i);
                await ic.ExecuteNonQueryAsync();
            }
            await tx.CommitAsync();
            return projectId;
        }
        catch { await tx.RollbackAsync(); throw; }
    }

    public async Task UpdateWithImagesAsync(ProjectFormVm vm)
    {
        var urls = ParseImageUrls(vm.ImageUrls);
        await using var conn = _db.Open();
        await using var tx = await conn.BeginTransactionAsync();
        try
        {
            const string sql = """
                UPDATE portfolio.project
                SET course_id=@cid, title=@t, description=@d, video_url=@v
                WHERE project_id=@id;
                """;
            await using var cmd = new NpgsqlCommand(sql, conn, tx);
            cmd.Parameters.AddWithValue("id", vm.ProjectId);
            cmd.Parameters.AddWithValue("cid", vm.CourseId);
            cmd.Parameters.AddWithValue("t", vm.Title.Trim());
            cmd.Parameters.AddWithValue("d", (object?)vm.Description ?? DBNull.Value);
            cmd.Parameters.AddWithValue("v", (object?)vm.VideoUrl ?? DBNull.Value);
            await cmd.ExecuteNonQueryAsync();

            const string delSql = "DELETE FROM portfolio.project_image WHERE project_id=@id;";
            await using var del = new NpgsqlCommand(delSql, conn, tx);
            del.Parameters.AddWithValue("id", vm.ProjectId);
            await del.ExecuteNonQueryAsync();

            for (int i = 0; i < urls.Count; i++)
            {
                const string imgSql = """
                    INSERT INTO portfolio.project_image (project_id, image_url, sort_order)
                    VALUES (@p, @u, @s);
                    """;
                await using var ic = new NpgsqlCommand(imgSql, conn, tx);
                ic.Parameters.AddWithValue("p", vm.ProjectId);
                ic.Parameters.AddWithValue("u", urls[i]);
                ic.Parameters.AddWithValue("s", i);
                await ic.ExecuteNonQueryAsync();
            }
            await tx.CommitAsync();
        }
        catch { await tx.RollbackAsync(); throw; }
    }

    public async Task DeleteAsync(int id)
    {
        await using var conn = _db.Open();
        await using var cmd = new NpgsqlCommand("DELETE FROM portfolio.project WHERE project_id=@id;", conn);
        cmd.Parameters.AddWithValue("id", id);
        await cmd.ExecuteNonQueryAsync();
    }

    private static List<string> ParseImageUrls(string raw)
    {
        return (raw ?? "").Split('\n', StringSplitOptions.RemoveEmptyEntries)
            .Select(s => s.Trim())
            .Where(s => s.Length > 0 && UrlRx.IsMatch(s))
            .ToList();
    }
}