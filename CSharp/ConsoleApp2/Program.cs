namespace ConsoleApp2
{
    public class Program
    {
        public static void Main()
        {
            int rollNo;
            string? name;
            float marks1, marks2, marks3;

            #region Inputs
            Console.Write("Enter your name: ");
            name = Console.ReadLine();

            Console.Write("Enter your roll number: ");
            rollNo = Convert.ToInt32(Console.ReadLine());

            Console.Write("Enter your marks for subject 1: ");
            marks1 = Convert.ToSingle(Console.ReadLine());

            Console.Write("Enter your marks for subject 2: ");
            marks2 = Convert.ToSingle(Console.ReadLine());

            Console.Write("Enter your marks for subject 3: ");
            marks3 = Convert.ToSingle(Console.ReadLine()); 
            #endregion

            #region Output
            if (name != null)
            {
                var student = new Student(rollNo, name, marks1, marks2, marks3);

                Console.WriteLine("\nStudent Details:");
                Console.WriteLine("---------------------------------------------");
                student.DisplayDetails();
                Console.WriteLine("---------------------------------------------");
                student.DisplayAverage();
                Console.WriteLine("---------------------------------------------");
                student.DisplayGrade();
                Console.WriteLine("---------------------------------------------");
                if (student.IsPassed())
                {
                    Console.WriteLine("Status: Passed");
                }
                else
                {
                    Console.WriteLine("Status: Failed");
                }
                Console.WriteLine("---------------------------------------------");
                Console.WriteLine("Percentage: " + student.CalculatePercentage() + "%");
                Console.WriteLine("---------------------------------------------");
            } 
            #endregion
        }
    }

    public class Student(
        int rollNo,
        string name,
        float marks1,
        float marks2,
        float marks3)
    {
        #region Getters and Setters
        public int RollNo { get; set; } = rollNo;
        public string Name { get; set; } = name;
        public float Marks1 { get; set; } = marks1;
        public float Marks2 { get; set; } = marks2;
        public float Marks3 { get; set; } = marks3; 
        #endregion

        public void DisplayDetails()
        {
            Console.WriteLine("Roll No: " + RollNo + " | Name: " + Name + " | ");
            Console.WriteLine("Marks1: " + Marks1 + " | Marks2: " + Marks2 + " | Marks3: " + Marks3);
        }

        public float CalculateAverage()
        {
            return (Marks1 + Marks2 + Marks3) / 3;
        }

        public string CalculateGrade()
        {
            float average = CalculateAverage();

            if (average >= 90)
                return "A++";
            else if (average >= 80)
                return "A";
            else if (average >= 75)
                return "B";
            else if (average >= 70)
                return "C";
            else if (average >= 60)
                return "D";
            else if (average >= 50)
                return "E";
            else
                return "F";
        }

        public void DisplayGrade()
        {
            string grade = CalculateGrade();
            Console.WriteLine("Grade: " + grade);
        }

        public void DisplayAverage()
        {
            float average = CalculateAverage();
            Console.WriteLine("Average Marks: " + average);
        }

        public float CalculateTotal()
        {
            return Marks1 + Marks2 + Marks3;
        }

        public Boolean IsPassed()
        {
            return CalculateTotal() >= 133;
        }

        public float CalculatePercentage()
        {
            return (CalculateTotal() / 300) * 100;
        }
    }
}
