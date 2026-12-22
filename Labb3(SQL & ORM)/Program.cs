using Labb3_SQL___ORM_.Data;
using Spectre.Console;

namespace Labb3_SQL___ORM_
{
    internal class Program
    {
        static void Main(string[] args)
        {
            using var context = new SchoolDBContext();

            bool isRunning = true;
            while (isRunning)
            {
                Console.WriteLine("\n");
                var choice = AnsiConsole.Prompt(new SelectionPrompt<string>()
                             .Title("Choose an option")
                             .AddChoices("Get all students", "Get students in a class", "AddS tudent", "Show Staff", "Add Staff", "Exit"));

                AnsiConsole.Clear();

                switch (choice)
                {
                    case "Get all students":
                        StudentService.ShowAllStudents(context);
                        break;
                    case "Get students in a class":
                        StudentService.ShowStudentsInClass(context);
                        break;
                    case "Add Student":
                        StudentService.AddStudent(context);
                        break;
                    case "Show Staff":
                        StaffService.ShowStaff(context);
                        break;
                    case "Add Staff":
                        StaffService.AddStaff(context);
                        break;
                    case "Exit":
                        isRunning = false;
                        break;
                   
                }

            }
            


        }
    }
}
