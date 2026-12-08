namespace ConsoleApp2
{
    public class Program
    {
        public static void Main(string[] args)
        {
            int rollNo;
            String ?name;
            float marks1, marks2, marks3;



            Console.Write("Enter your name: ");
            name = Console.ReadLine();//null
          

            Console.Write("Enter your roll number: ");
            rollNo = Convert.ToInt32(Console.ReadLine());

         

            Console.Write("Enter your marks for subject 1: ");
            marks1 = Convert.ToSingle(Console.ReadLine());


            Console.Write("Enter your marks for subject 2: ");  
            marks2 = Convert.ToSingle(Console.ReadLine());  
           

            Console.Write("Enter your marks for subject 3: ");
            marks3 = Convert.ToSingle(Console.ReadLine());

            if (name != null)
            {
            Student student = new Student(rollNo,name,marks1, marks2,marks3);
            Console.WriteLine("\nStudent Details:");
            Console.WriteLine("---------------------------------------------");
            student.DisplayDetails();
            Console.WriteLine("---------------------------------------------");
            student.DisplayAverage();
            Console.WriteLine("---------------------------------------------");
            student.DisplayGrade();
            Console.WriteLine("---------------------------------------------");
                
            }


        }
    }

    public class Student
    {
       private int rollNo;
       private String name;
       private float marks1, marks2, marks3;



        public Student(int rollNo, String name, float marks1, float marks2, float marks3)
        {
            this.rollNo = rollNo;
            this.name = name;
            this.marks1 = marks1;
            this.marks2 = marks2;
            this.marks3 = marks3;
        }

        #region Getters and Setter of alls
        public int RollNo
        {
            get { return rollNo; }
            set { rollNo = value; }
        }

        public String Name
        {
            get { return name; }
            set { name = value; }
        }
        public float Marks1
        {
            get { return marks1; }
            set { marks1 = value; }
        }
        public float Marks2 { 
            get { return marks2; }
            set { marks2 = value; }
        }
        public float Marks3
        {
            get { return marks3; }
            set { marks3 = value; }
        }
        #endregion

        public void DisplayDetails()
        {
            Console.WriteLine("Roll No: " + rollNo + " | "+ "Name: " + name+ " | ");
            Console.WriteLine("Marks1: " + marks1 + " | " + "Marks2: " + marks2 + " | " + "Marks3: " + marks3);
            
        }

        public float CalculateAverage()
        {
            return (marks1 + marks2 + marks3) / 3;
        }
        #region Calculate_Grade
        public String CalculateGrade()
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
        #endregion

        public void DisplayGrade()
        {
            String grade = CalculateGrade();
            Console.WriteLine("Grade: " + grade);
        }

        public void DisplayAverage()
        {
            float average = CalculateAverage();
            Console.WriteLine("Average Marks: " + average);
        }
    }
}
