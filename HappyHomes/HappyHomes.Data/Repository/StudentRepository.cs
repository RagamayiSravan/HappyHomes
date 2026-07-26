using HappyHomes.Data.Entities;
using HappyHomes.Data.Interface;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HappyHomes.Data.Repository
{
    public class StudentRepository : IStudentRepository
    {
        private readonly GeneralContext _context;

        public StudentRepository()
        {
            _context = new GeneralContext();
        }

        public IQueryable<Student> GetAlll()
        {
            return _context.Students;   // ❗ NO ToList()
        }
        public List<Student> GetAll()
        {
            return _context.Students.ToList();
        }

        public Student GetById(int id)
        {
            return _context.Students.Find(id);
        }

        public void Insert(Student student)
        {
            _context.Students.Add(student);
            _context.SaveChanges();
        }

        public void Update(Student student)
        {
            _context.Entry(student).State = EntityState.Modified;
            _context.SaveChanges();
        }
    }
}
