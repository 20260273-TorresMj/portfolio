using Npgsql;
using Portfolio.Data;
using Portfolio.Models;
using Portfolio.Models.ViewModels;
using System.Text.RegularExpressions;

namespace Portfolio.Repositories;

public class ProjectRepository : IProjectRepository
{
    private readonly Db _db;
    private static readonly Regex UrlRx = new(@"^https?://", RegexOptions.Compiled);

    public ProjectRepository(Db db) => _db = db;

    public async Task<List<Project>> GetByCourseAsync(int courseId) =>
        await QueryAsync("WHERE p.course_id = @id", ("id", courseId));

    public async Task<List<Project>> GetAllAsync() => await QueryAsync(null);

    public async Task<Project?> GetByIdAsync(int id)
    {
        var list = await QueryAsync("WHERE p.project_id = @id", ("id", id));
        return list.FirstOrDefault();
    }

    private async Task<List<Project>> QueryAsync(string? where, params (string, object)[] ps)
    {
        var sql = $"""
            SELECT p.project_id, p.course_id, p.title, p.description, p.video_url,
                   p.created_on, c.code
            FROM portfolio.project p
            JOIN portfolio.course c ON c.course_id = p.course_id
            {where ?? ""}
            ORDER BY p.created_on DESC, p.project_id DESC;
            """;
        var list = new List<Project>();
        await using var conn = _db.Open();
        await using var cmd = new NpgsqlCommand(sql, conn);
        foreach (var (n, v) in ps) cmd.Parameters.AddWithValue(n, v);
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

    // TRANSACTION: insert project + all images atomically.
    public async Task<int> CreateWithImagesAsync(ProjectFormVm vm)
    {
        var urls = ParseImageUrls(vm.ImageUrls);
        await using var conn = _db.Open();
        await using var tx = await conn.BeginTransactionAsync();
        try
        {
            await using var cmd = new NpgsqlCommand("""
                INSERT INTO portfolio.project (course_id, title, description, video_url)
                VALUES (@cid, @t, @d, @v) RETURNING project_id;
                """, conn, tx);
            cmd.Parameters.AddWithValue("cid", vm.CourseId);
            cmd.Parameters.AddWithValue("t", vm.Title.Trim());
            cmd.Parameters.AddWithValue("d", (object?)vm.Description ?? DBNull.Value);
            cmd.Parameters.AddWithValue("v", (object?)vm.VideoUrl ?? DBNull.Value);
            var projectId = (int)(await cmd.ExecuteScalarAsync())!;

            for (int i = 0; i < urls.Count; i++)
            {
                await using var ic = new NpgsqlCommand("""
                    INSERT INTO portfolio.project_image (project_id, image_url, sort_order)
                    VALUES (@p, @u, @s);
                    """, conn, tx);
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

    // TRANSACTION: update project + replace images atomically.
    public async Task UpdateWithImagesAsync(ProjectFormVm vm)
    {
        var urls = ParseImageUrls(vm.ImageUrls);
        await using var conn = _db.Open();
        await using var tx = await conn.BeginTransactionAsync();
        try
        {
            await using (var cmd = new NpgsqlCommand("""
                UPDATE portfolio.project
                SET course_id=@cid, title=@t, description=@d, video_url=@v
                WHERE project_id=@id;
                """, conn, tx))
            {
                cmd.Parameters.AddWithValue("id", vm.ProjectId);
                cmd.Parameters.AddWithValue("cid", vm.CourseId);
                cmd.Parameters.AddWithValue("t", vm.Title.Trim());
                cmd.Parameters.AddWithValue("d", (object?)vm.Description ?? DBNull.Value);
                cmd.Parameters.AddWithValue("v", (object?)vm.VideoUrl ?? DBNull.Value);
                await cmd.ExecuteNonQueryAsync();
            }

            await using (var del = new NpgsqlCommand(
                "DELETE FROM portfolio.project_image WHERE project_id=@id;", conn, tx))
            {
                del.Parameters.AddWithValue("id", vm.ProjectId);
                await del.ExecuteNonQueryAsync();
            }

            for (int i = 0; i < urls.Count; i++)
            {
                await using var ic = new NpgsqlCommand("""
                    INSERT INTO portfolio.project_image (project_id, image_url, sort_order)
                    VALUES (@p, @u, @s);
                    """, conn, tx);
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
        await using var cmd = new NpgsqlCommand(
            "DELETE FROM portfolio.project WHERE project_id=@id;", conn);
        cmd.Parameters.AddWithValue("id", id);
        await cmd.ExecuteNonQueryAsync();
    }

    private static List<string> ParseImageUrls(string raw) =>
        (raw ?? "").Split('\n', StringSplitOptions.RemoveEmptyEntries)
            .Select(s => s.Trim())
            .Where(s => s.Length > 0 && UrlRx.IsMatch(s))
            .ToList();
}