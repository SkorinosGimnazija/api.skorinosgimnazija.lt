namespace API.Endpoints.Courses.Stats;

public sealed class GetCourseStatsEndpoint(AppDbContext dbContext)
    : Endpoint<GetCourseStatsRequest, GetCourseStatsResponse, CourseMapper>
{
    public override void Configure()
    {
        Get("courses/stats");
        Roles(Auth.Role.Manager, Auth.Role.Admin);
    }

    public override async Task HandleAsync(GetCourseStatsRequest req, CancellationToken ct)
    {
        var courses = await dbContext.Courses.AsNoTracking()
            .Include(x => x.Creator)
            .Where(x => x.EndDate >= req.StartDate && x.EndDate <= req.EndDate)
            .OrderBy(x => x.Creator.Name)
            .ThenByDescending(x => x.StartDate)
            .ThenByDescending(x => x.Id)
            .Select(x => Map.FromEntity(x))
            .ToListAsync(ct);

        var byCreator = courses
            .GroupBy(x => new { x.CreatorId, x.CreatorName })
            .Select(g => new GetCourseStatsResponse.TeacherStatsResponse
            {
                Id = g.Key.CreatorId,
                Name = g.Key.CreatorName,
                RecordsCount = g.Count(),
                TotalDuration = g.Sum(x => x.DurationInHours),
                Courses = g.ToList()
            })
            .ToList();

        await Send.OkAsync(new()
        {
            RecordsCount = courses.Count,
            TotalDuration = courses.Sum(x => x.DurationInHours),
            Teachers = byCreator
        }, ct);
    }
}