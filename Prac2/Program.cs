using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace Prac2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Student> students = new List<Student>();
            Student student = new Student("Amahle",80);
            //student.returnStudent(); 
            addStudents(students);
            showStudents(students);
            highestRankingStudent(students);
        }

        static void addStudents(List<Student> list)
        {
            string name;
            int age;
            double average;
            while (true)
            {
                Console.WriteLine("Enter student name( enter zzz to exit): ");
                name = Console.ReadLine();
                if (name == "zzz")
                    break;
                else
                {
                    while (true)
                    {
                        if(name.Length >= 3)
                        {
                            break;
                        }
                        Console.WriteLine("Name must be of length 3 or more\nTry again ( enter zzz to exit): ");
                        name = Console.ReadLine();
                    }
                    while (true)
                    {
                        Console.Write("Enter student age between 10 - 80: ");
                        if (int.TryParse(Console.ReadLine(), out age) && age >= 10 && age <= 80)
                            break;
                        Console.WriteLine("Invalid input. Please enter a valid number between 10 and 80.");
                    }

                }
                while (true)
                {
                    Console.Write("Enter student average (0 - 100): ");
                    if (double.TryParse(Console.ReadLine(), out average) && average >= 0 && average <= 100)
                        break;
                    Console.WriteLine("Invalid input. Please enter a number between 0 and 100.");
                }

                list.Add(new Student(name, age, average));
                
            }
        }
        static void showStudents(List<Student> students)
        {
            if(students.Count > 0)
            {
                foreach (Student item in students)
                {
                    item.returnStudent();
                    Console.WriteLine();
                }
            }
            else
            {
                Console.WriteLine("No students available");
            }
        }
        static void highestRankingStudent(List<Student> students) 
        {
            if (students.Count > 0)
            {
                Student highest = students[0];
                foreach (Student item in students)
                {
                    if (item.getAverage() > highest.getAverage())
                    {
                        highest = item;
                    }
                }

                Console.WriteLine("Highest ranking student:\n");
                highest.returnStudent();
            }
            else
            {
                Console.WriteLine("No students available");
            }
        }

    }

    class Student
    {
        private string name;
        private int age;
        private double average = 80.7;

        public Student(string name, int age, double average)
        {
            this.name = name;
            this.age = age;
            this.average = average;
        }
        public Student(string name, int age)
        {
            this.name = name;
            this.age = age;
        }
        public Student()
        {
            name = "Amale";
            age = 50;
            average = 85.6;
        }
        public Student( string name)
        {
            this.name = name;
        }
        public Student(int age)
        {
            this.age = age;
        }
        public void returnStudent()
        {
            Console.WriteLine("Name: " + name +"\nAge: " + age +"\nPassword: "+getPassword()+ "\nAverage = "+ getAverage());
        }

        public string getPassword()
        {
            int digit1;
            int digit2;

            if(age >= 10 && age <= 80)
            {
                digit1 = age / 10;
                digit2 = age % 10;
                return name.Substring(0, 3)+(digit1+digit2).ToString() ;
            }
            else
            {
                return "Age must be between 10 and 80";
            }       
        }
        public double getAverage()
        {
            return average;
        }
    }
}
