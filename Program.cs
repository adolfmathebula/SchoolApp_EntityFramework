using Microsoft.EntityFrameworkCore;
using SchoolApp.Models;

var connectionString = Environment.GetEnvironmentVariable("SCHOOLDB_CONN");

if (string.IsNullOrEmpty(connectionString))
{
    Console.WriteLine("SCHOOLDB_CONN is not set.");
    return;
}
else
{
    Console.WriteLine($"Connection string: {connectionString}");
}

var optionsBuilder = new DbContextOptionsBuilder<SchoolDbContext>();
optionsBuilder.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString));

using var context = new SchoolDbContext(optionsBuilder.Options);

var students = context.Students.ToList();
Console.WriteLine($"Total students: {students.Count}");
