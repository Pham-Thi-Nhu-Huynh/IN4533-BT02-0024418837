using Npgsql;

var app = WebApplication.CreateBuilder(args).Build();
var connectionString = app.Configuration.GetConnectionString("EduHub")
    ?? throw new InvalidOperationException("Chưa cấu hình kết nối PostgreSQL.");

app.MapGet("/api/v1/courses/{courseId:int}/registrations", async (int courseId) =>
{
    await using var conn = new NpgsqlConnection(connectionString);
    await conn.OpenAsync();

    const string checkSql = "SELECT COUNT(*) FROM courses WHERE id = @courseId";

    await using var checkCmd = new NpgsqlCommand(checkSql, conn);
    checkCmd.Parameters.AddWithValue("courseId", courseId);

    var count = (long)(await checkCmd.ExecuteScalarAsync())!;

    if (count == 0)
    {
        return Results.NotFound(new
        {
            message = "Không tìm thấy khóa học."
        });
    }

    const string sql = @"
        SELECT id, member_id, course_id, status
        FROM registrations
        WHERE course_id = @courseId
        ORDER BY id";
    await using var cmd = new NpgsqlCommand(sql, conn);
    cmd.Parameters.AddWithValue("courseId", courseId);

    await using var reader = await cmd.ExecuteReaderAsync();

    var danhSach = new List<object>();
    while (await reader.ReadAsync())
    {
        danhSach.Add(new
        {
            id = reader.GetInt32(0),
            memberId = reader.GetInt32(1),
            courseId = reader.GetInt32(2),
            status = reader.GetString(3)
        });
    }

    return Results.Ok(danhSach);
});



app.MapPost("/api/v1/courses/{courseId:int}/registrations",
    async (int courseId, CreateRegistrationRequest request) =>
{
    if (courseId <= 0 || request.MemberId <= 0)
    {
        return Results.BadRequest(new
        {
            message = "Mã khóa học hoặc mã thành viên không hợp lệ."
        });
    }

    await using var conn = new NpgsqlConnection(connectionString);
    await conn.OpenAsync();

    const string sql = @"
        INSERT INTO registrations (member_id, course_id)
        VALUES (@memberId, @courseId)
        RETURNING id, member_id, course_id, status";

    await using var cmd = new NpgsqlCommand(sql, conn);
    cmd.Parameters.AddWithValue("memberId", request.MemberId);
    cmd.Parameters.AddWithValue("courseId", courseId);

    try
    {
        await using var reader = await cmd.ExecuteReaderAsync();
        await reader.ReadAsync();

        var registration = new
        {
            id = reader.GetInt32(0),
            memberId = reader.GetInt32(1),
            courseId = reader.GetInt32(2),
            status = reader.GetString(3)
        };

        return Results.Created(
            $"/api/v1/registrations/{registration.id}",
            registration);
    }
    catch (PostgresException ex) when (ex.SqlState == "23505")
    {
        return Results.Problem(
            type: "about:blank",
            title: "Conflict",
            statusCode: 409,
            detail: $"Thành viên có ID {request.MemberId} đã đăng ký khóa học có ID {courseId}.");
    }
    catch (PostgresException ex) when (ex.SqlState == "23503")
    {
        return Results.NotFound(new
        {
            message = "Không tìm thấy thành viên hoặc khóa học."
        });
    }
});

app.Run();

record CreateRegistrationRequest(int MemberId);

