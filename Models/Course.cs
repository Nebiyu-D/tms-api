public class Course
{
    public required string Id { get; init; }
    public required string Title { get; init; }
    public int Capacity { get; init; }
    public int EnrolledCount { get; set; }
}