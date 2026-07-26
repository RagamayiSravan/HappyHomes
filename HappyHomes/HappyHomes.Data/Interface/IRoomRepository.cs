using HappyHomes.Data.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HappyHomes.Data.Interface
{
    public interface IRoomRepository
    {
        List<Room> GetAll();
        Room GetById(int id);
        void Insert(Room room);
        void Update(Room room);
        void Delete(int id); // good practice to include delete
    }
}
