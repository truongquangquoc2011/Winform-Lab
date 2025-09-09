using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab01_03
{
    public class Student : Person
    {
        private float averageScore;
        private string faculty;

        public Student() { }

        public Student(string id, string fullname, float averageScore, string faculty)
            : base(id, fullname)
        {
            this.AverageScore = averageScore;
            this.Faculty = faculty;
        }

        public float AverageScore
        {
            get => averageScore;
            set => averageScore = value;
        }

        public string Faculty
        {
            get => faculty;
            set => faculty = value;
        }

        public override void Input()
        {
            base.Input();
            Console.Write("Nhap khoa: ");
            Faculty = Console.ReadLine();
            Console.Write("Nhap diem trung binh: ");
            AverageScore = float.Parse(Console.ReadLine());
        }

        public override void Output()
        {
            base.Output();
            Console.WriteLine("Diem trung binh: {0} - Khoa: {1}", this.AverageScore, this.Faculty);
        }
    }

}
