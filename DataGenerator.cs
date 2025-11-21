using NPlus1Example.Models;

namespace NPlus1Example;

public static class DataGenerator
{
    public static List<Classroom> GetClassrooms()
        => [
            new() { Id = "A001", Name = "Programming 1", StudentsCount = 31, TeacherId = "1001" },
            new() { Id = "A002", Name = "Language 1", StudentsCount = 42, TeacherId = "1003" },
            new() { Id = "A003", Name = "Science 1", StudentsCount = 51, TeacherId = "1003" },
            new() { Id = "A004", Name = "Arts 1", StudentsCount = 19, TeacherId = "1002" },
            new() { Id = "A005", Name = "Math 1", StudentsCount = 26, TeacherId = "1001" },
            new() { Id = "A006", Name = "Algebra 1", StudentsCount = 33, TeacherId = "1003" },
            new() { Id = "A007", Name = "Programming 2", StudentsCount = 50, TeacherId = "1002" },
            new() { Id = "A008", Name = "Programming 3", StudentsCount = 38, TeacherId = "1002" },
            new() { Id = "A009", Name = "Math 2", StudentsCount = 28, TeacherId = "1001" },
            new() { Id = "A010", Name = "Science 2", StudentsCount = 37, TeacherId = "1003" },
            new() { Id = "A011", Name = "Programming 4", StudentsCount = 22, TeacherId = "1002" },
            new() { Id = "A012", Name = "Arts 2", StudentsCount = 25, TeacherId = "1003" },
            new() { Id = "A013", Name = "Science 3", StudentsCount = 31, TeacherId = "1001" },
            new() { Id = "A014", Name = "Arts 3", StudentsCount = 61, TeacherId = "1003" },
            new() { Id = "A015", Name = "Language 2", StudentsCount = 56, TeacherId = "1003" },
            new() { Id = "A016", Name = "Programming 5", StudentsCount = 61, TeacherId = "1001" },
            new() { Id = "A017", Name = "Arts 4", StudentsCount = 41, TeacherId = "1002" },
            new() { Id = "A018", Name = "Science 4", StudentsCount = 37, TeacherId = "1002" },
            new() { Id = "A019", Name = "Programming 6", StudentsCount = 35, TeacherId = "1001" },
            new() { Id = "A020", Name = "Language 3", StudentsCount = 29, TeacherId = "1003" }
        ];

    public static List<Teacher> GetTeachers()
        => [
            new() { Id = "1001", FullName = "Mark Dawson", Age = 31 },
            new() { Id = "1002", FullName = "Harry Kamper", Age = 37 },
            new() { Id = "1003", FullName = "Erik Donalson", Age = 33 }
        ];
}