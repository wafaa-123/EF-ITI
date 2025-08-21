using System;
using EF_ITI.Models;
using EF_ITI;
using EF_ITI.Models;

namespace EF_ITI
{
    class Program
    {
        static void Main(string[] args)
        {
            using (var context = new ITIDbContext())
            {
          
                var student = new Student
                {
                    FName = "Ali",
                    LName = "Hassan",
                    Address = "Cairo",
                    Age = 22,
                    Dep_Id = 1   
                };

                context.Students.Add(student);
                context.SaveChanges();
                
                foreach (var s in context.Students)
                {
                    Console.WriteLine($"ID: {s.ID}, Name: {s.FName} {s.LName}, Age: {s.Age}");
                }
            }

            
        }
    }
}
