namespace API.Endpoints.Achievements.Stats;

using API.Endpoints.Users;
using JetBrains.Annotations;

[PublicAPI]
public record GetAchievementStatsResponse
{
    public required int RecordsCount { get; init; }

    public required int StudentsCount { get; init; }

    public required int TeachersCount { get; init; }

    public required List<TypeStatsResponse> TypeStats { get; init; }

    [PublicAPI]
    public record TypeStatsResponse
    {
        public required int Id { get; init; }

        public required string Name { get; init; }

        public required int Count { get; init; }

        public required List<TypeAchievementResponse> Achievements { get; init; }
    }

    [PublicAPI]
    public record TypeAchievementResponse
    {
        public required int Id { get; init; }

        public required string Name { get; init; }

        public required DateOnly Date { get; init; }

        public required int CreatorId { get; init; }

        public required string CreatorName { get; init; }

        public required int ScaleId { get; init; }

        public required string ScaleName { get; init; }

        public required List<UserResponse> AdditionalTeachers { get; init; }

        public required List<AchievementStudentResponse> Students { get; init; }
    }
}