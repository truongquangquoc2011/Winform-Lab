using System;
using System.Collections.Generic;
using System.Data.Entity.Migrations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using lab05_DAL.Entities;

namespace lab05_BUS
{
    public class StudentService
    {
        public List<Student> GetAll()
        {
            SVDBContext context = new SVDBContext();
            return context.Student.ToList();
        }

        public List<Student> GetAllHasNoMajor()
        {
            SVDBContext context = new SVDBContext();
            return context.Student.Where(p => p.MajorID == null).ToList();

        }

        public List<Student> GetAllHasNoMajor(int facultyID)
        {
            SVDBContext context = new SVDBContext();
            return context.Student.Where(p => p.MajorID == null && p.FacultyID == facultyID).ToList();
        }

        public Student FindByID(string studentID)
        {
            SVDBContext context = new SVDBContext();
            return context.Student.FirstOrDefault(p => p.StudentID == studentID);
        }

        public void InsertUpdate(Student s)
        {
            SVDBContext context = new SVDBContext();
            context.Student.AddOrUpdate(s);
            context.SaveChanges();
        }
    }
    }
