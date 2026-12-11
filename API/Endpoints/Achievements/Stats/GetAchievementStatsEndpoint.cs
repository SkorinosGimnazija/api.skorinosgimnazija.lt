namespace API.Endpoints.Achievements.Stats;

using API.Endpoints.Users;

public sealed class GetAchievementStatsEndpoint(AppDbContext dbContext)
    : Endpoint<GetAchievementStatsRequest, GetAchievementStatsResponse>
{
    public override void Configure()
    {
        Get("achievements/stats");
        Roles(Auth.Role.Manager, Auth.Role.Admin);
    }

    public override async Task HandleAsync(GetAchievementStatsRequest req, CancellationToken ct)
    {
        var achievements = await dbContext.Achievements.AsNoTracking()
                               .Where(x => x.Date >= req.StartDate && x.Date <= req.EndDate)
                               .OrderByDescending(x => x.Date)
                               .ThenByDescending(x => x.Id)
                               .Select(x => new
                               {
                                   x.Id,
                                   x.Name,
                                   x.Date,
                                   x.CreatorId,
                                   CreatorName = x.Creator.Name,
                                   x.ScaleId,
                                   ScaleName = x.Scale.Name,
                                   AdditionalTeachers = x.AdditionalTeachers
                                       .OrderBy(u => u.Name)
                                       .Select(u => new UserResponse
                                       {
                                           Id = u.Id,
                                           Name = u.Name,
                                           NormalizedName = u.NormalizedName
                                       })
                                       .ToList(),
                                   Students = x.Students
                                       .OrderBy(s => s.Name)
                                       .Select(s => new AchievementStudentResponse
                                       {
                                           Id = s.Id,
                                           Name = s.Name,
                                           ClassroomId = s.ClassroomId,
                                           ClassroomName = s.Classroom.Name,
                                           AchievementTypeId = s.AchievementTypeId,
                                           AchievementTypeName = s.AchievementType.Name
                                       })
                                       .ToList()
                               })
                               .ToListAsync(ct);

        var recordsCount = achievements.Count;
        var studentsCount = achievements.Sum(x => x.Students.Count);
        var totalTeachersCount = recordsCount + achievements.Sum(x => x.AdditionalTeachers.Count);

        var countByType = achievements
            .SelectMany(a => a.Students
                .GroupBy(s => new { s.AchievementTypeId, s.AchievementTypeName })
                .Select(g => new
                {
                    Type = g.Key,
                    Achievement = new GetAchievementStatsResponse.TypeAchievementResponse
                    {
                        Id = a.Id,
                        Name = a.Name,
                        Date = a.Date,
                        CreatorId = a.CreatorId,
                        CreatorName = a.CreatorName,
                        ScaleId = a.ScaleId,
                        ScaleName = a.ScaleName,
                        AdditionalTeachers = a.AdditionalTeachers,
                        Students = g.ToList()
                    }
                }))
            .GroupBy(x => x.Type)
            .Select(g => new GetAchievementStatsResponse.TypeStatsResponse
            {
                Id = g.Key.AchievementTypeId,
                Name = g.Key.AchievementTypeName,
                Count = g.Sum(x => x.Achievement.Students.Count),
                Achievements = g.Select(x => x.Achievement).ToList()
            })
            .OrderBy(x => x.Id)
            .ToList();

        await Send.OkAsync(new()
        {
            RecordsCount = recordsCount,
            StudentsCount = studentsCount,
            TeachersCount = totalTeachersCount,
            TypeStats = countByType
        }, ct);
    }
}