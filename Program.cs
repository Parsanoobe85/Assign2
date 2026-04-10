using Assignment2;
using System.Xml.Linq;

namespace assignment2
{
    internal class Program
    {
        static List<Student> studentlist = new List<Student>();
        static List<Course> courselist = new List<Course>();

        static void StudentSubMenu()
        {
            while (true)
            {
                try
                {
                    Console.WriteLine("========== Students Menu ==========\n");
                    Console.WriteLine("1. Add a new Student ");
                    Console.WriteLine("2. Remove a Student");
                    Console.WriteLine("3. Display All Students ");
                    Console.WriteLine("4. Back To Main Menu\n");
                    Console.Write("Your Choice: ");
                    int choice = Convert.ToInt32(Console.ReadLine());
                    switch(choice)
                    {
                        case 1: Console.Clear(); AddNewStudent();
                            break;
                        case 2: Console.Clear(); RemoveStudent();
                            break;
                        case 3: Console.Clear(); DisplayAllStudents();
                            break;
                        case 4: Console.Clear(); return;

                        default: throw new Exception();
                    }

                }
                catch (Exception ex) { Console.Clear(); Console.WriteLine("Error: Invalid Choice!\n"); }
            }

        }

        static void CourseSubMenu()
        {
            while (true)
            {
                try
                {
                    Console.WriteLine("========== Courses Menu ==========\n");
                    Console.WriteLine("1. Add a new Course ");
                    Console.WriteLine("2. Remove a Course");
                    Console.WriteLine("3. Display All Courses");
                    Console.WriteLine("4. Back To Main Menu\n");
                    Console.Write("Your Choice: ");
                    int choice = Convert.ToInt32(Console.ReadLine());
                    switch (choice)
                    {
                        case 1:
                            Console.Clear(); AddNewCourse();
                            break;
                        case 2:
                            Console.Clear(); RemoveCourse();
                            break;
                        case 3:
                            Console.Clear(); DisplayAllCourses();
                            break;
                        case 4: Console.Clear(); return;

                        default: throw new Exception();
                    }

                }
                catch (Exception ex) { Console.Clear(); Console.WriteLine("Error: Invalid Choice!\n"); }
            }
        }

        static void RegistrationSubMenu()
        {
            while (true)
            {
                try
                {
                    Console.WriteLine("========== Registration Menu ==========\n");
                    Console.WriteLine("1. Register a Student to a Course ");
                    Console.WriteLine("2. Remove a Student From a Course ");
                    Console.WriteLine("3. Display Registrations ");
                    Console.WriteLine("4. Back To Main Menu\n");
                    Console.Write("Your Choice: ");
                    int choice = Convert.ToInt32(Console.ReadLine());
                    switch (choice)
                    {
                        case 1:
                            Console.Clear(); RegisterStudentToCourse();
                            break;
                        case 2:
                            Console.Clear(); RemoveStudentFromCourse();
                            break;
                        case 3:
                            Console.Clear(); DisplayRegistrations();
                            break;
                        case 4: Console.Clear(); return;

                        default: throw new Exception();
                    }

                }
                catch (Exception ex) { Console.Clear(); Console.WriteLine("Error: Invalid Choice!\n"); }
            }
        }

        private static void RemoveStudentFromCourse()
        {
            throw new NotImplementedException();
        }

        private static void RemoveCourse()
        {
            throw new NotImplementedException();
        }

        private static void RemoveStudent()
        {
            while (true)
            {
                try
                {
                    Console.WriteLine("========== Removing a Student ==========\n");
                    if (studentlist.Count == 0) { Console.WriteLine("No Student Available To Remove!"); }
                    else
                    {
                        Console.Write("Please enter the Student ID to remove the student: ");
                        int choice = Convert.ToInt32(Console.ReadLine());
                        if (int.IsNegative(choice)) { throw new Exception(); }
                        bool Exists = false;

                        for (int i = 0; i < studentlist.Count; i++)
                        {
                            if (studentlist[i].Id == choice)
                            {
                                studentlist.RemoveAt(i);  
                                Console.WriteLine("\nStudent Removed Successfully!");
                                Exists = true;
                                break;
                            }
                        }

                        if (!Exists) { Console.WriteLine($"\nThe Student with the ID of #{choice} does not exist!"); }
                    }

                    Console.WriteLine("\nPress any key to continue...");
                    Console.ReadKey();
                    Console.Clear();
                    break;
                }
                catch (Exception ex) { Console.Clear(); Console.WriteLine("Error: Invalid Choice!\n"); }
            }

        }

        static void MainMenu()
        {
            while (true)
            {
                try
                {
                    Console.WriteLine("========= Menu =========\n");
                    Console.WriteLine("1. Student Menu ");
                    Console.WriteLine("2. Course Menu ");
                    Console.WriteLine("3. Registeration Menu ");
                    Console.WriteLine("4. Save Data ");
                    Console.WriteLine("5. Load Data ");
                    Console.WriteLine("6. Exit\n");
                    Console.Write("Your Choice: ");
                    int choice = Convert.ToInt32(Console.ReadLine());
                    switch (choice)
                    {
                        case 1:
                            Console.Clear(); StudentSubMenu();
                            break;
                        case 2:
                            Console.Clear(); CourseSubMenu();
                            break;
                        case 3:
                            Console.Clear(); RegistrationSubMenu();
                            break;
                        case 4:
                            Save();
                            break;
                        case 5:
                            Load();
                            break;
                        case 6:
                            /*Save()*/; Console.WriteLine("\nExiting Program..."); Environment.Exit(0);
                            break;

                        default: throw new Exception();

                    }
                }
                catch (Exception ex) { Console.Clear(); Console.WriteLine("Error: Invalid Choice!\n"); }
            }
        }

        static void Main(string[] args)
        {
            MainMenu();
        }

        private static void Load()
        {
            throw new NotImplementedException();
        }

        private static void Save()
        {
            throw new NotImplementedException();
        }

        private static void DisplayRegistrations()
        {
            throw new NotImplementedException();
        }

        private static void DisplayAllCourses()
        {
            Console.WriteLine("=========== All Courses ===========\n");
            if (courselist.Count == 0) { Console.WriteLine("No Course Was Found !"); }
            else
            {
                foreach (Course course in courselist) { Console.WriteLine(course); }
            }
            Console.WriteLine("\nPress any key to continue...");
            Console.ReadKey();
            Console.Clear();
            return;
        }

        private static void DisplayAllStudents()
        {
            Console.WriteLine("=========== All Students ===========\n");
            if (studentlist.Count == 0) { Console.WriteLine("No Student Was Found !"); }
            else
            {
                foreach(Student student in studentlist) {  Console.WriteLine(student); }
            }
            Console.WriteLine("\nPress any key to continue...");
            Console.ReadKey();
            Console.Clear();
            return;
        }

        private static void RegisterStudentToCourse()
        {
            try
            {
                Console.WriteLine("======== Available Courses ========\n");
                if (courselist.Count == 0)
                { 
                    Console.WriteLine("No Course Was Found !");
                    Console.WriteLine("\nPress any key to continue...");
                    Console.ReadKey();
                    Console.Clear();
                    return;
                }
                else
                {
                    foreach (Course course in courselist) { Console.WriteLine($"{course.CourseID}. {course.CourseName}"); }
                }
                Console.WriteLine("======== Available Students ========\n");
                if (studentlist.Count == 0) 
                { 
                    Console.WriteLine("No Student Was Found !");
                    Console.WriteLine("\nPress any key to continue...");
                    Console.ReadKey();
                    Console.Clear();
                    return;
                }
                else
                {
                    foreach (Student student in studentlist) { Console.WriteLine($"{student.Id}. {student.Name}"); }
                }
                Console.Write("Enter the ID of the student you'd like to register: ");
                int ChosenSID = Convert.ToInt32(Console.ReadLine());
                Console.Write("Enter the ID of the course you'd like to register the student in: ");
                int ChosenCID = Convert.ToInt32(Console.ReadLine());
                if (int.IsNegative(ChosenCID) || int.IsNegative(ChosenSID)) { throw new Exception(); }


            }
            catch (Exception ex) { Console.Clear(); Console.WriteLine($"Error: Invalid Choice\n"); }
        }

        private static void AddNewCourse()
        {
            while (true)
            {
                try
                {
                    Console.WriteLine("--------- Add a new Course --------\n");
                    Console.WriteLine("Course Details\n" +
                                      "--------------\n");
                    Console.Write("Course Name: ");
                    string CourseName = Console.ReadLine();
                    if (string.IsNullOrEmpty(CourseName)) { throw new Exception("Course Name cannot be empty!"); }
                    if(CourseName.Length > 20) { throw new Exception("Course Name is too long!"); }
                    Console.Write("Number of Credit Hours: ");
                    int CreditHours = Convert.ToInt32(Console.ReadLine());
                    if(int.IsNegative(CreditHours)) { CreditHours = 0; }
                    Course course = new Course(CourseName, CreditHours);
                    courselist.Add(course);
                    Console.WriteLine("\nCourse was added successfully");
                    Console.WriteLine("\nPress any key to return...");
                    Console.ReadKey();
                    Console.Clear();
                    break;
                }
                catch (Exception ex) { Console.Clear(); Console.WriteLine($"Error: {ex.Message}\n"); }
            }
        }

        private static void AddNewStudent()
        {
            while (true)
            {
                try
                {
                    Console.WriteLine("-------- Add a new Student -------\n");
                    Console.WriteLine("Student Details\n" +
                                      "---------------\n");
                    Console.Write("Student First Name: ");
                    string FirstName = Console.ReadLine();
                    Console.Write("Student Last Name: ");
                    string LastName = Console.ReadLine();
                    if (string.IsNullOrEmpty(FirstName) || string.IsNullOrEmpty(LastName)) { throw new Exception("Name cannot be empty!"); }
                    string FullName = string.Concat(char.ToUpper(FirstName[0]) + FirstName.Substring(1), " ", char.ToUpper(LastName[0]) + LastName.Substring(1));
                    Console.Write("Student Email: ");
                    string Email = Console.ReadLine();
                    if (string.IsNullOrEmpty(Email)) { Email = "No Email Provided"; }
                    Student student = new Student(FullName, Email);
                    studentlist.Add(student);
                    Console.WriteLine("\nStudent was added successfully");
                    Console.WriteLine("\nPress any key to return...");
                    Console.ReadKey();
                    Console.Clear();
                    break;
                }
                catch (Exception ex)
                {
                    Console.Clear(); Console.WriteLine($"Error: {ex.Message}\n");
                }
            }
        }
    }
}