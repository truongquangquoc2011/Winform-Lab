using System;
using System.Collections.Generic;
using System.Linq;

namespace Lab01_02
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Student> studentList = new List<Student>();

            bool exit = false;
            while (!exit)
            {
                Console.WriteLine("=== MENU ===");
                Console.WriteLine("1. Them sinh vien");
                Console.WriteLine("2. Hien thi danh sach sinh vien");
                Console.WriteLine("3. Danh sach sinh vien khoa CNTT");
                Console.WriteLine("4. Sinh vien co diem TB >= 5");
                Console.WriteLine("5. Sap xep theo diem TB tang dan");
                Console.WriteLine("6. Sinh vien khoa CNTT co diem TB >= 5");
                Console.WriteLine("7. Sinh vien co DTB cao nhat va thuoc khoa CNTT");
                Console.WriteLine("8. Thong ke so luong theo xep loai");
                Console.WriteLine("0. Thoat");
                Console.Write("Chon chuc nang (0-8): ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        AddStudent(studentList);
                        break;
                    case "2":
                        DisplayStudentList(studentList);
                        break;
                    case "3":
                        DisplayStudentsByFaculty(studentList, "CNTT");
                        break;
                    case "4":
                        DisplayStudentsWithHighAverageScore(studentList, 5);
                        break;
                    case "5":
                        SortStudentsByAverageScore(studentList);
                        break;
                    case "6":
                        DisplayStudentsByFacultyAndScore(studentList, "CNTT", 5);
                        break;
                    case "7":
                        DisplayStudentsWithHighestAverageScoreByFaculty(studentList, "CNTT");
                        break;
                    case "8":
                        CountStudentsByClassification(studentList);
                        break;
                    case "0":
                        exit = true;
                        Console.WriteLine("Ket thuc chuong trinh.");
                        break;
                    default:
                        Console.WriteLine("Tuy chon khong hop le. Vui long chon lai.");
                        break;
                }

                Console.WriteLine();
            }
        }

        static void AddStudent(List<Student> studentList)
        {
            Console.WriteLine("=== Nhap thong tin sinh vien ===");
            Student student = new Student();
            student.Input();
            studentList.Add(student);
            Console.WriteLine("Them sinh vien thanh cong!");
        }

        static void DisplayStudentList(List<Student> studentList)
        {
            Console.WriteLine("=== Danh sach sinh vien ===");
            foreach (Student student in studentList)
            {
                student.Show();
            }
        }

        static void DisplayStudentsByFaculty(List<Student> studentList, string faculty)
        {
            Console.WriteLine($"=== Danh sach sinh vien thuoc khoa {faculty} ===");
            var students = studentList.Where(s =>
                s.Faculty.Equals(faculty, StringComparison.OrdinalIgnoreCase)).ToList();
            DisplayStudentList(students);
        }

        static void DisplayStudentsWithHighAverageScore(List<Student> studentList, float minDTB)
        {
            Console.WriteLine($"=== Danh sach sinh vien co diem TB >= {minDTB} ===");
            var students = studentList.Where(s => s.AverageScore >= minDTB).ToList();
            DisplayStudentList(students);
        }

        static void SortStudentsByAverageScore(List<Student> studentList)
        {
            Console.WriteLine("=== Danh sach sinh vien theo diem TB tang dan ===");
            var sortedStudents = studentList.OrderBy(s => s.AverageScore).ToList();
            DisplayStudentList(sortedStudents);
        }

        static void DisplayStudentsByFacultyAndScore(List<Student> studentList, string faculty, float minDTB)
        {
            Console.WriteLine($"=== Sinh vien khoa {faculty} co DTB >= {minDTB} ===");
            var students = studentList.Where(s =>
                s.AverageScore >= minDTB && s.Faculty.Equals(faculty, StringComparison.OrdinalIgnoreCase)).ToList();
            DisplayStudentList(students);
        }

        static void DisplayStudentsWithHighestAverageScoreByFaculty(List<Student> studentList, string faculty)
        {
            Console.WriteLine($"=== Sinh vien co DTB cao nhat thuoc khoa {faculty} ===");
            var studentsByFaculty = studentList.Where(s =>
                s.Faculty.Equals(faculty, StringComparison.OrdinalIgnoreCase)).ToList();

            if (studentsByFaculty.Count == 0)
            {
                Console.WriteLine("Khong co sinh vien nao thuoc khoa nay.");
                return;
            }

            float maxScore = studentsByFaculty.Max(s => s.AverageScore);
            var topStudents = studentsByFaculty.Where(s => s.AverageScore == maxScore).ToList();

            DisplayStudentList(topStudents);
        }

        static void CountStudentsByClassification(List<Student> studentList)
        {
            Console.WriteLine("=== So luong sinh vien theo xep loai ===");

            var groups = studentList.GroupBy(s => GetClassification(s.AverageScore))
                                    .Select(g => new { Classification = g.Key, Count = g.Count() });

            foreach (var group in groups)
            {
                Console.WriteLine($"{group.Classification}: {group.Count}");
            }
        }

        static string GetClassification(float averageScore)
        {
            if (averageScore >= 9) return "Xuat sac";
            if (averageScore >= 8) return "Gioi";
            if (averageScore >= 7) return "Kha";
            if (averageScore >= 5) return "Trung binh";
            return "Yeu";
        }
    }
}
