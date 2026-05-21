using Microsoft.EntityFrameworkCore;
using project01.Data;
using project01.Models;

namespace project01
{
    internal class Program
    {
        static void Main(string[] args)
        {
           AppDbContext db = new AppDbContext();
            //Department dep1 = new Department { Name = "HR" };
            //Department dep2 = new Department { Name = "PR" };
            //db.Departments.Add(dep1);
            //db.Departments.Add(dep2);
            //db.SaveChanges();
            //Student st1 = new Student
            //{
            //    Name = "Ahmed",
            //    DepartmentId = dep1.Id
            //};

            //Student st2 = new Student
            //{
            //    Name = "Mohammed",
            //    DepartmentId = dep2.Id
            //};

            //db.Students.Add(st1);
            //db.Students.Add(st2);

            //db.SaveChanges();

            var dept = db.Departments
             .Include(x => x.Students)
             .ToList();

            Console.WriteLine("=================================");
            Console.WriteLine("Student Name | Department Name");
            Console.WriteLine("=================================");

            foreach (var d in dept) {

                foreach (var s in d.Students)
                {
                    Console.WriteLine($"{s.Name,-12} | {d.Name}");
                }
            }



        }
    }
}
