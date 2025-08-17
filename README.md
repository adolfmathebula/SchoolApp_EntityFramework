# School App EntityFramework

A C# console application demonstrating Entity Framework Core with MySQL. The app connects to a local MySQL database, reads student data, and will support basic CRUD operations such as adding, updating, and deleting records.

## Files Folder

The `./files` folder contains:

- **scaffold.txt** – pre-written commands for scaffolding the database.
- **notes.txt** – helpful instructions and references related to the project.

## Scaffolding the Database

To scaffold the database, you can use the commands in `./files/scaffold.txt`

```bash
# Set the environment variable for the connection string in program.cs
export SCHOOLDB_CONN="server=localhost;port=3306;database=SchoolDB;user=root;password=<password>"

# Scaffold all tables into the Models folder (overwrites existing files)
dotnet ef dbcontext scaffold "server=localhost;port=3306;database=SchoolDB;user=root;password=<password>" Pomelo.EntityFrameworkCore.MySql -o Models --force

# Or Scaffold with a specific DbContext and without OnConfiguring
# My preference: this avoids the #warning message in SchoolDbContext that exposes the password
dotnet ef dbcontext scaffold "server=localhost;port=3306;database=SchoolDB;user=root;password=<password>" Pomelo.EntityFrameworkCore.MySql -o Models --context SchoolDbContext --no-onconfiguring --force


