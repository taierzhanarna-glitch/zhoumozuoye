namespace 作业6.Models;

public class SpecialtyCountViewModel
{
    public string Specialty { get; init; } = string.Empty;
    public int Count { get; init; }
}

public class AnalyticsViewModel
{
    public int TotalStudents { get; init; }
    public int SpecialtyCount { get; init; }
    public int StudentsWithAvatar { get; init; }
    public int StudentsWithoutAvatar { get; init; }
    public IReadOnlyList<SpecialtyCountViewModel> SpecialtyCounts { get; init; } = [];
    public IReadOnlyList<Student> RecentStudents { get; init; } = [];
}
