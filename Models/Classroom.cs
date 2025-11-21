namespace NPlus1Example.Models;

public class Classroom
{
    public string? Id { get; set; }

    public string? Name { get; set; }

    public int StudentsCount { get; set; }

    public string? TeacherId { get; set; }

    public Teacher? Teacher { get; set; }

    public string GetReport()
        => $"Classroom: {Name} | Students: {StudentsCount} | Teacher: {Teacher?.FullName}";
}