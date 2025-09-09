using System;
using System.Collections.Generic;
using System.Linq;

namespace Lab01_03
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Student> studentList = new List<Student>();
            List<Teacher> teacherList = new List<Teacher>();

            bool exit = false;
            while (!exit)
            {
                Console.WriteLine("=== MENU ===");
                Console.WriteLine("1. Them sinh vien");
                Console.WriteLine("2. Them giao vien");
                Console.WriteLine("3. Xuat danh sach sinh vien");
                Console.WriteLine("4. Xuat danh sach giao vien");
                Console.WriteLine("5. So luong tung danh sach");
                Console.WriteLine("6. Xuat danh sach sinh vien khoa CNTT");
                Console.WriteLine("7. Xuat giao vien co dia chi chua 'Quan 9'");
                Console.WriteLine("8. Sinh vien co DTB cao nhat thuoc khoa CNTT");
                Console.WriteLine("9. Thong ke so luong sinh vien theo xep loai");
                Console.WriteLine("0. Thoat");
                Console.Write("Chon chuc nang (0-9): ");

                string choice = Console.ReadLine();
                Console.WriteLine();

                switch (choice)
                {
                    case "1":
                        AddStudent(studentList);
                        break;
                    case "2":
                        AddTeacher(teacherList);
                        break;
                    case "3":
                        DisplayStudents(studentList);
                        break;
                    case "4":
                        DisplayTeachers(teacherList);
                        break;
                    case "5":
                        CountLists(studentList, teacherList);
                        break;
                    case "6":
                        DisplayStudentsByFaculty(studentList, "CNTT");
                        break;
                    case "7":
                        DisplayTeachersByAddress(teacherList, "Quan 9");
                        break;
                    case "8":
                        DisplayTopStudentByFaculty(studentList, "CNTT");
                        break;
                    case "9":
                        CountStudentsByClassification(studentList);
                        break;
                    case "0":
                        exit = true;
                        Console.WriteLine("Ket thuc chuong trinh.");
                        break;
                    default:
                        Console.WriteLine("Tuy chon khong hop le!");
                        break;
                }

                Console.WriteLine();
            }
        }

        // ==== CAC HAM HO TRO ====

        static void AddStudent(List<Student> list)
        {
            Student s = new Student();
            s.Input();
            list.Add(s);
            Console.WriteLine("Them sinh vien thanh cong!");
        }

        static void AddTeacher(List<Teacher> list)
        {
            Teacher t = new Teacher();
            t.Input();
            list.Add(t);
            Console.WriteLine("Them giao vien thanh cong!");
        }

        static void DisplayStudents(List<Student> list)
        {
            Console.WriteLine("=== Danh sach sinh vien ===");
            foreach (var s in list)
            {
                s.Output();
            }
        }

        static void DisplayTeachers(List<Teacher> list)
        {
            Console.WriteLine("=== Danh sach giao vien ===");
            foreach (var t in list)
            {
                t.Output();
            }
        }

        static void CountLists(List<Student> students, List<Teacher> teachers)
        {
            Console.WriteLine("Tong so sinh vien: {0}", students.Count);
            Console.WriteLine("Tong so giao vien: {0}", teachers.Count);
        }

        static void DisplayStudentsByFaculty(List<Student> list, string faculty)
        {
            Console.WriteLine("=== Sinh vien thuoc khoa {0} ===", faculty);
            var result = list.Where(s => s.Faculty.Equals(faculty, StringComparison.OrdinalIgnoreCase)).ToList();
            foreach (var s in result)
                s.Output();
        }

        static void DisplayTeachersByAddress(List<Teacher> list, string keyword)
        {
            Console.WriteLine("=== Giao vien co dia chi chua '{0}' ===", keyword);
            var result = list.Where(t => t.Address != null &&
                             t.Address.IndexOf(keyword, StringComparison.OrdinalIgnoreCase) >= 0).ToList();

            foreach (var t in result)
                t.Output();
        }

        static void DisplayTopStudentByFaculty(List<Student> list, string faculty)
        {
            Console.WriteLine("=== Sinh vien co DTB cao nhat va thuoc khoa {0} ===", faculty);
            var students = list.Where(s => s.Faculty.Equals(faculty, StringComparison.OrdinalIgnoreCase)).ToList();
            if (students.Count == 0)
            {
                Console.WriteLine("Khong co sinh vien nao thuoc khoa nay.");
                return;
            }

            float maxScore = students.Max(s => s.AverageScore);
            var topStudents = students.Where(s => s.AverageScore == maxScore).ToList();
            foreach (var s in topStudents)
                s.Output();
        }

        static void CountStudentsByClassification(List<Student> list)
        {
            Console.WriteLine("=== So luong sinh vien theo xep loai ===");
            var groups = list.GroupBy(s => GetClassification(s.AverageScore))
                             .Select(g => new { Classification = g.Key, Count = g.Count() });
            foreach (var g in groups)
            {
                Console.WriteLine("{0}: {1}", g.Classification, g.Count);
            }
        }

        static string GetClassification(float score)
        {
            if (score >= 9) return "Xuat sac";
            if (score >= 8) return "Gioi";
            if (score >= 7) return "Kha";
            if (score >= 5) return "Trung binh";
            return "Yeu";
        }
    }
}
