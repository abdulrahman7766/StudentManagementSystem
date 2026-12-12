using System.Numerics;

namespace StudentManagementSystem
{
    internal class Program
    {
        private static List<String> Names = new();
        private static List<int> Ages = new();
        private static List<double> Grades = new();
        
        static void Main(string[] args)
        {
            while (true)
            {
                Console.WriteLine("StudentManagementSystem");
                Console.WriteLine("-------------------------------------");

                Console.WriteLine("1.Add Student");
                Console.WriteLine("2.View student data");
                Console.WriteLine("3.Search Student");
                Console.WriteLine("4.Delet Student");
                Console.WriteLine("5.Exit");

                Console.Write(" Enter your choice : ");
                var Choice = Console.ReadLine();
                Console.WriteLine("----------------------------------");
                if(Choice == "1")
                {
                    AddStudent();
                }
                else if(Choice == "2")
                {
                    DisplayStudent();
                }
                else if(Choice == "3")
                {
                    SearchStudent();
                }
                else if( Choice == "4")
                {
                    DeleteStudent();
                }
                else if (Choice == "5")
                {
                    Console.WriteLine("Good Bye");
                    break;
                }
                else
                {
                    Console.WriteLine("Invalid Choice");
                }

                  
            }

            

        }

        // اضافة الطلاب
        private static void AddStudent()
        {
            while (true)
            {
                Console.Write("Enter Student Name : ");
                var Name = Console.ReadLine();

                Console.Write("Enter Student Age : ");
                if (!int.TryParse(Console.ReadLine(), out int Age))
                {
                    Console.WriteLine("Please enter a valid value");
                    Console.WriteLine("-----------------------------------");

                    continue;
                }

                Console.Write("Enter Student Grade : ");
                if (!double.TryParse(Console.ReadLine(), out double Grade))
                {
                    Console.WriteLine("Please enter a valid value");
                    Console.WriteLine("-----------------------------------");
                    continue;
                }

                Names.Add(Name);
                Ages.Add(Age);
                Grades.Add(Grade);

                Console.WriteLine("Add Sucsess");
                Console.WriteLine("-----------------------------------");

                Console.Write("Do you want to add another student? (Yes/No)  : ");
                var input =Console.ReadLine();
                if (input.Equals("Yes", StringComparison.OrdinalIgnoreCase))
                {
                   continue;
                }
                if(input.Equals("No", StringComparison.OrdinalIgnoreCase))
                {
                    break;
                }
                else
                {
                    Console.WriteLine("please Enter (Yes OR No)");
                    
                }
            }
           
        }

        // عرض بيانات الطالب
        private static void DisplayStudent()
        {
            Console.Write("Enter the name of the student whose data you want to view. :    ");
            var Name = Console.ReadLine();
            bool Display = false;
            for (int i = 0; i < Names.Count; i++)
            {
                if (Names[i].Equals(Name, StringComparison.OrdinalIgnoreCase))
                {

                    Console.WriteLine($"Name : {Names[i]}");
                    Console.WriteLine($"Age  : {Ages[i]}");
                    Console.WriteLine($"Grade :{Grades[i]}");
                    Console.WriteLine("------------------------------");
                    Display = true;
                }
            }
            if(Display == false)
            {
                Console.WriteLine("Student Not Found");
            }
        }

        // البحث عن طالب
        private static void SearchStudent()
        {
            Console.Write("Enter the name of the student you want to search for  :   ");
            var Name = Console.ReadLine();

            bool Search = false;

            for (int i = 0; i < Names.Count; i++)
            {
                if(Names[i].Equals(Name,StringComparison.OrdinalIgnoreCase))
                {
                    Console.WriteLine($"Name : {Names[i]}");
                    Console.WriteLine($"Age : {Ages[i]}");
                    Console.WriteLine($"Grade {Grades[i]}");
                    Console.WriteLine("-----------------------------------");

                     Search = true;
                }
            }

            if (Search == false)
            {
                Console.WriteLine("Student Not Found");
            }
        }

        // حذف طالب
        private static void DeleteStudent()
        {
            Console.Write("Enter the name of the student you want to delete");
            var Name = Console.ReadLine();

            bool Delet = false;
            for(int i = 0; i < Names.Count; i++)
            {
                if (Names[i].Equals(Name,StringComparison.OrdinalIgnoreCase))
                {
                    Names.RemoveAt(i);
                    Ages.RemoveAt(i);
                    Grades.RemoveAt(i);

                    Delet = true;
                    Console.WriteLine("Student Deleted Successfully");

                    break;
                }

            }
            if (Delet == false)
            {
                Console.WriteLine("Student Not Found");
            }

        }
    }
}

