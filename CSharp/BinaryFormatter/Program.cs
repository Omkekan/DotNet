using System;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;

namespace _26Demo_BinaryFormatter
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string filePath = @"D:\WORK\Visual Studio\CSharp\BinaryFormatter\Data\text.txt";

            Emp emp = new Emp();
            emp.Id = 11;
            emp.Name = "Hugh Jackman";
            emp.Address = "NYC";

            Book book = new Book();
            book.Id = 001;
            book.Name = "Trust the process";

            #region Write 

            //FileStream fs = null;

            //if (File.Exists(filePath))
            //{
            //    fs = new FileStream(filePath, FileMode.Append, FileAccess.Write);

            //}
            //else
            //{
            //    fs = new FileStream(filePath, FileMode.Create, FileAccess.Write);

            //}

            //BinaryFormatter bf = new BinaryFormatter();
            //BinaryFormatter bf1 = new BinaryFormatter();
            //bf.Serialize(fs, emp);
            //bf1.Serialize(fs, book);

            //fs.Close();

            //Console.WriteLine("Done");

            #endregion

            #region Read
            FileStream fs = null;
            if (File.Exists(filePath))
            {
                fs = new FileStream(filePath, FileMode.Open, FileAccess.Read);
            }
            else
            {
                Console.WriteLine("File does not exist!");
            }

            BinaryFormatter bf = new BinaryFormatter();
            Emp emp1 = bf.Deserialize(fs) as Emp;
            Book book1 = bf.Deserialize(fs) as Book;

            fs.Close();


            emp1.GetEmpDetails();
            book1.GetBookDetails();
            #endregion

        }
    }

    [Serializable]
    public class Emp
    {
        private int _Id;
        [NonSerialized]
        private string _Name;
        private string _Address;

        public string Address
        {
            get { return _Address; }
            set { _Address = value; }
        }

        public string Name
        {
            get { return _Name; }
            set { _Name = value; }
        }

        public int Id
        {
            get { return _Id; }
            set { _Id = value; }
        }
        public void GetEmpDetails()
        {
            Console.WriteLine($"Id: {Id}, Name: {Name}, Address: {Address}");
        }
    }

    [Serializable]
    public class Book
    {
        private int _Id;
        private string _Name;
        


        public string Name
        {
            get { return _Name; }
            set { _Name = value; }
        }

        public int Id
        {
            get { return _Id; }
            set { _Id = value; }
        }
        public void GetBookDetails()
        {
            Console.WriteLine($"Id: {Id}, Name: {Name}");
        }
    }
}