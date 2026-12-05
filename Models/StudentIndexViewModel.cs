namespace 作业6.Models;

public class StudentIndexViewModel
{
    public IReadOnlyList<Student> Students { get; init; } = [];
    public string? SearchString { get; init; }
    public int TotalCount { get; init; }
    public int PageNumber { get; init; }
    public int TotalPages { get; init; }
    public bool HasPreviousPage => PageNumber > 1;
    public bool HasNextPage => PageNumber < TotalPages;
}
