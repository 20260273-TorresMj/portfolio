using Npgsql;
using Portfolio.Data;
using Portfolio.Models;
using Portfolio.Models.ViewModels;

namespace Portfolio.Repositories;

public class ProjectImageRepository : IProjectImageRepository
{
    private readonly Db _db;
    public ProjectImageRepository(Db db) => _db = db;

    public async Task<List<ProjectImage>> GetByProjectAsync(int projectId)
    {
        const string sql = """
            SELECT image_id, project_id, image_url, caption, sort_order
            FROM portfolio.project_image
            WHERE project_id = @p
            ORDER BY sort_order, image_id;
            """;
        var list = new List<ProjectImage>();
        await using var conn = _db.Open();
        await using var cmd = new NpgsqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("p", projectId);
        await using var r = await cmd.ExecuteReaderAsync();
        while (await r.ReadAsync())
            list.Add(new ProjectImage
            {
                ImageId = r.GetInt32(0),
                ProjectId = r.GetInt32(1),
                ImageUrl = r.GetString(2),
                Caption = r.IsDBNull(3) ? null : r.GetString(3),
                SortOrder = r.GetInt32(4)
            });
        return list;
    }

    public async Task<ProjectImage?> GetByIdAsync(int id)
    {
        const string sql = """
            SELECT image_id, project_id, image_url, caption, sort_order
            FROM portfolio.project_image WHERE image_id=@id;
            """;
        await using var conn = _db.Open();
        await using var cmd = new NpgsqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("id", id);
        await using var r = await cmd.ExecuteReaderAsync();
        if (!await r.ReadAsync()) return null;
        return new ProjectImage
        {
            ImageId = r.GetInt32(0),
            ProjectId = r.GetInt32(1),
            ImageUrl = r.GetString(2),
            Caption = r.IsDBNull(3) ? null : r.GetString(3),
            SortOrder = r.GetInt32(4)
        };
    }

    public async Task CreateAsync(ImageFormVm vm)
    {
        await using var conn = _db.Open();
        await using var cmd = new NpgsqlCommand("""
            INSERT INTO portfolio.project_image (project_id, image_url, caption, sort_order)
            VALUES (@p, @u, @c, @s);
            """, conn);
        cmd.Parameters.AddWithValue("p", vm.ProjectId);
        cmd.Parameters.AddWithValue("u", vm.ImageUrl.Trim());
        cmd.Parameters.AddWithValue("c", (object?)vm.Caption ?? DBNull.Value);
        cmd.Parameters.AddWithValue("s", vm.SortOrder);
        await cmd.ExecuteNonQueryAsync();
    }

    public async Task UpdateAsync(ImageFormVm vm)
    {
        await using var conn = _db.Open();
        await using var cmd = new NpgsqlCommand("""
            UPDATE portfolio.project_image
            SET image_url=@u, caption=@c, sort_order=@s
            WHERE image_id=@id;
            """, conn);
        cmd.Parameters.AddWithValue("id", vm.ImageId);
        cmd.Parameters.AddWithValue("u", vm.ImageUrl.Trim());
        cmd.Parameters.AddWithValue("c", (object?)vm.Caption ?? DBNull.Value);
        cmd.Parameters.AddWithValue("s", vm.SortOrder);
        await cmd.ExecuteNonQueryAsync();
    }

    public async Task DeleteAsync(int id)
    {
        await using var conn = _db.Open();
        await using var cmd = new NpgsqlCommand(
            "DELETE FROM portfolio.project_image WHERE image_id=@id;", conn);
        cmd.Parameters.AddWithValue("id", id);
        await cmd.ExecuteNonQueryAsync();
    }
}