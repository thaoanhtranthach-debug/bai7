using LAB5_DAL.Entities;
using System;
using System.Collections.Generic;
using System.Data.Entity.Migrations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.Entity; 

namespace LAB5_BUS
{
    public class StudentService
    {
        public List<Student> GetAll()
        {
            StudentModel context = new StudentModel();
            // SỬA: Thêm .Include("Faculty") và .Include("Major")
            return context.Students
                          .Include("Faculty")
                          .Include("Major")
                         
                          .ToList();
        }

        public List<Student> GetAllHasNoMajor()
        {
            StudentModel context = new StudentModel();
            // SỬA: Thêm .Include("Faculty") và .Include("Major")
            return context.Students
                          .Include("Faculty")
                          .Include("Major")
                          .Where(p => p.MajorID == null)
                          .ToList();
        }

        public List<Student> GetAllHasNoMajor(int facultyID)
        {
            StudentModel context = new StudentModel();
            // SỬA: Thêm .Include("Faculty") và .Include("Major")
            return context.Students
                          .Include("Faculty")
                          .Include("Major")
                          .Where(p => p.MajorID == null && p.FacultyID == facultyID)
                          .ToList();
        }

        public Student FindById(string studentId)
        {
            StudentModel context = new StudentModel();
            // NÊN THÊM .Include() ở đây nếu bạn cần hiển thị Faculty/Major ngay sau khi FindById
            return context.Students
                          .Include("Faculty")
                          .Include("Major")
                          .FirstOrDefault(p => p.StudentID == studentId);
        }

        // Phương thức InsertUpdate không cần sửa
        public void InsertUpdate(Student s)
        {
            StudentModel context = new StudentModel();
            context.Students.AddOrUpdate(s);
            context.SaveChanges();
        }
    }
}