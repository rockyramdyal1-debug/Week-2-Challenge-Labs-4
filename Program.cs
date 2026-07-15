namespace FinalGrade
{
    class Program
    {
        static void Main()
        {
            // Student Form
            Student student1 = new Student();
            Console.WriteLine(" Student Data:");

            // User enters a roll number
            Console.WriteLine("Input a Student ID Number:");
            student1.ID = Convert.ToInt32(Console.ReadLine());

            // Enter Student name
            Console.WriteLine("Enter Student Name:");
            student1.Name = Console.ReadLine();

            // Inpute grades for Physics, Chemistry, and Computer Application
            Console.WriteLine("Enter the grade for Physics:");
            student1.Physics = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("Enter the grade for Chemistry:");
            student1.Chemistry = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("Enter the grade for Computer Application:");
            student1.ComputerApplication = Convert.ToInt32(Console.ReadLine());

            // GPA of the three classes
            student1.Total = student1.Physics + student1.Chemistry + student1.ComputerApplication;
            student1.Percentage = student1.Total / 3.0;

            // Determine the division of the student
            if (student1.Percentage >= 60)
            {
                student1.Division = "First";
            }
            else if (student1.Percentage >= 45)
            {
                student1.Division = "Second";
            }
            else if (student1.Percentage >= 33)
            {
                student1.Division = "Third";
            }
            else
            {
                student1.Division = "Fail";
            }

            // Displays the students grades
            Console.WriteLine(" Student Grades");
            Console.WriteLine("Student ID Number : " + student1.ID);
            Console.WriteLine("Name of Student : " + student1.Name);
            Console.WriteLine("Grade in Physics : " + student1.Physics);
            Console.WriteLine("Grade in Chemistry : " + student1.Chemistry);
            Console.WriteLine("Grade in Computer Application : " + student1.ComputerApplication);

            // limits the percentage to 2 decimal places 
            Console.WriteLine("Grade Total = " + student1.Total);
            Console.WriteLine("Percentage = {0:F2}", student1.Percentage);
            Console.WriteLine("Division = " + student1.Division);
        }
    }
    class Student
    {
        // Holds student's data
        public int ID;
        public string Name;

        // Holds the grades
        public double Physics;
        public double Chemistry;
        public double ComputerApplication;

        // Holds Calculation
        public double Total;
        public double Percentage;
        public string Division;
    }
}
