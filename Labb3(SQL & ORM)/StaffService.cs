using Labb3_SQL___ORM_.Data;
using Labb3_SQL___ORM_.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Spectre.Console;
using System;
using System.Collections.Generic;
using System.Text;

namespace Labb3_SQL___ORM_
{
    internal static class StaffService
    {
        public static void ShowStaff(SchoolDBContext context)
        {
            var roles = context.Roles.ToList();
            if (roles.Count == 0)
            {
                AnsiConsole.MarkupLine("[red]No staffs found.[/]");
                return;
            }
            var options = new List<string>() { "All"};
            options.AddRange(roles.Select(r => r.Name));
            var selected = AnsiConsole.Prompt(
                                    new SelectionPrompt<string>()
                                    .Title("Show which staff?")
                                    .AddChoices(options));
            var query = context.Staff.Include(s => s.Role).AsQueryable();
            if (selected != "All")
            {
                query = query.Where(s => s.Role.Name == selected);
            }

            var staff = query.OrderBy(s => s.LastName).ToList();
            foreach (var s in staff)
            {
                Console.WriteLine($"{s.FirstName} {s.LastName}");
            }
        }

        public static void AddStaff(SchoolDBContext context)
        {
            var roles = context.Roles.ToList();
            if (roles.Count == 0)
            {
                AnsiConsole.MarkupLine("[red]No roles found. Add a role first.[/]");
                return;
            }
            var firstName = AnsiConsole.Ask<string>("First name:");
            var lastName = AnsiConsole.Ask<string>("Last name:");
            var selectedRole = AnsiConsole.Prompt(new SelectionPrompt<Role>()
                                        .Title("Choose a Role")
                                        .UseConverter(r => r.Name)
                                        .AddChoices(roles));

            var staff = new Staff()
            {
                FirstName = firstName,
                LastName = lastName,
                RoleId = selectedRole.RoleId
            };
            context.Staff.Add(staff);

            try
            {
                context.SaveChanges();
                AnsiConsole.MarkupLine("[green]Staff added.[/]");

            }
            catch (DbUpdateException)
            {

                AnsiConsole.MarkupLine("[red]Could not save to the database.[/]");
            }
        }
    }
}
