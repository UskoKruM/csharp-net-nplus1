using NPlus1Example;
using NPlus1Example.Models;
using System.Diagnostics;

/*
Stopwatch stopwatch = Stopwatch.StartNew();

List<Classroom> classrooms = DataGenerator.GetClassrooms();

foreach (Classroom classroom in classrooms)
    classroom.Teacher = await GetTeacherById(classroom.TeacherId);

foreach (Classroom classroom in classrooms)
    Console.WriteLine(classroom.GetReport());

stopwatch.Stop();
Console.WriteLine($"Tiempo de ejecución: {stopwatch.ElapsedMilliseconds} ms.");

static async Task<Teacher> GetTeacherById(string? id)
{
    await Task.Delay(1000);

    List<Teacher> teachers = DataGenerator.GetTeachers();

    return teachers.FirstOrDefault(t => t.Id == id) ?? new();
}
*/

Stopwatch stopwatch = Stopwatch.StartNew();

List<Classroom> classrooms = DataGenerator.GetClassrooms();
List<Teacher> teachers = DataGenerator.GetTeachers();

Dictionary<string, Teacher> teachersById =
    teachers
        .Where(t => t.Id is not null)
        .ToDictionary(t => t.Id!);

foreach (Classroom classroom in classrooms)
{
    if (classroom.TeacherId is not null &&
            teachersById.TryGetValue(classroom.TeacherId, out Teacher? teacher))
    {
        classroom.Teacher = teacher;
    }
}

foreach (Classroom classroom in classrooms)
    Console.WriteLine(classroom.GetReport());

stopwatch.Stop();
Console.WriteLine($"Tiempo de ejecución: {stopwatch.ElapsedMilliseconds} ms.");