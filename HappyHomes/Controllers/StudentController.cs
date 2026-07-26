using HappyHomes.Data.Entities;
using HappyHomes.Data.Interface;
using HappyHomes.Data.Repository;
using System;
using System.Linq;
using System.Web.Mvc;
using System.Data.Entity;

namespace HappyHomes.Controllers
{
    public class StudentsController : Controller
    {
        private readonly IStudentRepository _repo;
        private readonly IRoomRepository _roomRepo;

        public StudentsController()
        {
            _repo = new StudentRepository();
            _roomRepo = new RoomRepository();
        }

        public ActionResult Index()
        {
            return View();   // ⭐ No Model Passing
        }

        // ⭐ DataTable AJAX
        public JsonResult GetStudents()
        {
            var data = _repo.GetAll()
                .Select(x => new
                {
                    x.StudentId,
                    x.FullName,
                    x.StudentPhone,
                   
                    Room = x.Room.RoomNumber,
               
                }).ToList();

            return Json(data, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public ActionResult Save(Student model)
        {
            if (model.StudentId == 0)
            {
                model.CreatedDate = DateTime.Now;
                model.IsActive = true;
                _repo.Insert(model);
            }
            else
            {
                var existing = _repo.GetById(model.StudentId);
                if (existing != null)
                {
                    existing.FullName = model.FullName;
                    existing.StudentPhone = model.StudentPhone;
                    existing.Address = model.Address;
                    existing.PermanentAddress = model.PermanentAddress;
                    existing.RoomId = model.RoomId;
                    existing.JoinDate = model.JoinDate;
                    existing.FatherName = model.FatherName;
                    existing.FatherPhone = model.FatherPhone;
                    existing.MotherName = model.MotherName;
                    existing.MotherPhone = model.MotherPhone;
                    existing.Guardian = model.Guardian;
                    existing.AadharCardNumber = model.AadharCardNumber;
                    
                    _repo.Update(existing);
                }
            }

            return Json(true);
        }

        public JsonResult GetById(int id)
        {
            var data = _repo.GetById(id);
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        public ActionResult View(int id)
        {
            var student = _repo.GetAll()
                .Where(x => x.StudentId == id)
                .Select(x => new Student
                {
                    StudentId = x.StudentId,
                    FullName = x.FullName,
                    StudentPhone = x.StudentPhone,
                    JoinDate = x.JoinDate,
                    Address = x.Address,
                    PermanentAddress = x.PermanentAddress,
                    FatherName = x.FatherName,
                    FatherPhone = x.FatherPhone,
                    MotherName = x.MotherName,
                    MotherPhone = x.MotherPhone,
                    Guardian = x.Guardian,
                    AadharCardNumber = x.AadharCardNumber,

                    // ⭐ THIS IS KEY
                    Room = new Room
                    {
                        RoomId = x.Room.RoomId,
                        RoomNumber = x.Room.RoomNumber
                    }
                })
                .FirstOrDefault();

            return View(student);
        }


        public ActionResult Edit(int id)
        {
            var student = _repo.GetById(id);
            if (student == null)
            {
                return HttpNotFound();
            }
            ViewBag.Rooms = _roomRepo.GetAll();
            return View(student);
        }

        public ActionResult Create()
        {
            ViewBag.Rooms = _roomRepo.GetAll();
            return View();
        }


        public JsonResult GetRooms()
        {
            var rooms = _roomRepo.GetAll()
                .Select(x => new
                {
                    x.RoomId,
                    x.RoomNumber
                }).ToList();

            return Json(rooms, JsonRequestBehavior.AllowGet);
        }
    }
}