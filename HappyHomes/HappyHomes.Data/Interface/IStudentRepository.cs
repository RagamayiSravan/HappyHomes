using HappyHomes.Data.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HappyHomes.Data.Interface
{
    public interface IStudentRepository
    {
        IQueryable<Student> GetAlll();
        List<Student> GetAll();
        Student GetById(int id);
        void Insert(Student student);
        void Update(Student student);
    }
}
