using ConsoleApp14.Models;
using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography.X509Certificates;
public partial class Program
{
    public static void Main(string[] args)
    {
        using (var context = new AppDbContext())
        {
            if (!context.Departments.Any())
            {
                var departments = new[]
                {
                    new Department { Name = "HR" },
                    new Department { Name = "IT" },
                    new Department { Name = "Sales" }
                };

                context.Departments.AddRange(departments);
                context.SaveChanges();
            }
        }
    }

    private static void Main1(string[] args)
    {
        using (var context = new AppDbContext())
        {
            context.Database.Migrate();



            if (!context.Departments.Any())
            {
                Department[] department = NewMethod();

                context.Departments.AddRange(department);
                context.SaveChanges();

                var existingContacts = context.Contacts.Where(c => c.DepartmentId == null).ToList();
                int departmentCount = department.Length;

                for (int i = 0; i < existingContacts.Count; i++)
                {
                    existingContacts[i].DepartmentId = department[i % departmentCount].Id;
                }

                context.SaveChanges();
            }

            else
            {
                Console.WriteLine("Нет доступных отделов.");
            }

            var contacts = context.Contacts.Include(c => c.Department).ToList();

            foreach (var contact in contacts)
            {
                var departmentName = contact.Department?.Name ?? "Нет отдела";
                Console.WriteLine($"{contact.FullName} | {departmentName}");
            }
            var departments = context.Departments.Include(d => d.Contacts).ToList();

            foreach (var dept in departments)
            {
                var contactsList = string.Join(", ", dept.Contacts.Select(c => c.FullName).OrderBy(name => name));
                Console.WriteLine($"{dept.Name}: {contactsList}");
            }





        }
    }

    private static Department[] NewMethod()
    {
        return new[]
        {
            new Department { Name = "HR" },
            new Department { Name = "IT" },
            new Department { Name = "Sales" }

        };
    }
}