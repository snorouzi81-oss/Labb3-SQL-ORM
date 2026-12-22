using Labb3_SQL___ORM_.Data;
using Labb3_SQL___ORM_.Models;
using Microsoft.EntityFrameworkCore;
using Spectre.Console;
using System;
using System.Collections.Generic;
using System.Text;



namespace Labb3_SQL___ORM_
{
    internal static class StudentService
    {
        public static void ShowAllStudents(SchoolDBContext context)
        {

            string field = AnsiConsole.Prompt(new SelectionPrompt<string>()
                            .Title("Sort by")
                            .AddChoices("First name", "Last name"));

            string order = AnsiConsole.Prompt(new SelectionPrompt<string>()
                  .Title("Order")
                  .AddChoices("Ascending", "Descending"));


            var query = context.Students.AsQueryable();
            //IQueryable<Student> query = context.Students;

            if (field== "First name")
            {
                query = order == "Descending" ? query.OrderByDescending(s => s.FirstName) :
                                        query.OrderBy(s => s.FirstName);

            }
            else
            {
                query = order == "Descending" ? query.OrderByDescending(s => s.LastName) :
                                        query.OrderBy(s => s.LastName);
            }

            foreach (var s in query.ToList())
            {
                Console.WriteLine($"{s.FirstName} {s.LastName} - {s.PersonalNumber}");
            }
        }

        public static void ShowStudentsInClass(SchoolDBContext context)
        {
            var classes = context.Classes.ToList();
            if (classes.Count == 0)
            {
                AnsiConsole.MarkupLine("[red]No classes found.[/]");
                return;
            }

            Class selectedClass = AnsiConsole.Prompt(new SelectionPrompt<Class>()
                                        .Title("Choose a class")
                                        .UseConverter(c => c.ClassName)
                                        .AddChoices(classes));
            var students = context.Students
                      .Where(s => s.ClassId == selectedClass.ClassId)
                      .OrderBy(s => s.LastName)
                      .ToList();
            foreach (var s in students)
            {
                Console.WriteLine($"{s.FirstName} {s.LastName}");
            }
        }

        public static void AddStudent(SchoolDBContext context)
        {
            var classes = context.Classes.ToList();
            if (classes.Count == 0)
            {
                AnsiConsole.MarkupLine("[red]No classes found. Add a class first.[/]");
                return;
            }
            var firstName = AnsiConsole.Ask<string>("First name:");
            var lastName = AnsiConsole.Ask<string>("Last name:");
            var personalNumber = AnsiConsole.Ask<string>("Personal number (YYYYMMDD-XXXX):");
            Class selectedClass = AnsiConsole.Prompt(
                                            new SelectionPrompt<Class>()
                                                .Title("Choose a class")
                                                .UseConverter(c => c.ClassName)
                                                .AddChoices(classes));
            var student = new Student()
            {
                FirstName = firstName,
                LastName = lastName,
                PersonalNumber = personalNumber,
                ClassId = selectedClass.ClassId
            };
            context.Students.Add(student);
            try
            {
                context.SaveChanges();
                AnsiConsole.MarkupLine("[green]Student added.[/]");

            }
            catch (DbUpdateException)
            {

                AnsiConsole.MarkupLine("[red]Could not save to the database.[/]");
            }
            
        }
    }
}
