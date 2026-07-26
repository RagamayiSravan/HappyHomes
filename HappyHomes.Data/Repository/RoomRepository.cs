using HappyHomes.Data.Entities;
using HappyHomes.Data.Interface;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;

namespace HappyHomes.Data.Repository
{
    public class RoomRepository : IRoomRepository
    {
        private readonly GeneralContext _context;

        public RoomRepository()
        {
            _context = new GeneralContext();
        }

        public List<Room> GetAll()
        {
            return _context.Rooms.ToList();
        }

        public Room GetById(int id)
        {
            return _context.Rooms.Find(id);
        }

        public void Insert(Room room)
        {
            _context.Rooms.Add(room);
            _context.SaveChanges();
        }

        public void Update(Room room)
        {
            _context.Entry(room).State = EntityState.Modified;
            _context.SaveChanges();
        }

        public void Delete(int id)
        {
            var room = _context.Rooms.Find(id);
            if (room != null)
            {
                _context.Rooms.Remove(room);
                _context.SaveChanges();
            }
        }
    }
}