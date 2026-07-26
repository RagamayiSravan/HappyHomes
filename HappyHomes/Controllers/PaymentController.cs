using HappyHomes.Data.Entities;
using HappyHomes.Data.Interface;
using HappyHomes.Data.Repository;
using System;
using System.Linq;
using System.Web.Mvc;
using System.Data.Entity;

namespace HappyHomes.Controllers
{
    public class PaymentsController : Controller
    {
        private readonly IPaymentRepository _repo;
        private readonly IStudentRepository _studentRepo;

        public PaymentsController()
        {
            _repo = new PaymentRepository();
            _studentRepo = new StudentRepository();
        }

        // ✅ INDEX
        public ActionResult Index()
        {
            return View();
        }

        // ✅ CREATE PAGE
        public ActionResult Create()
        {
            return View();   // no ViewBag needed (AJAX loads students)
        }

        // 🔹 Get Payments (FOR GRID)
        public JsonResult GetPayments()
        {
            var data = _repo.GetAll()
                .Include(x => x.Student) // ⭐ IMPORTANT
                .Select(x => new
                {
                    x.PaymentId,
                    Student = x.Student.FullName,
                    Room = x.Student.Room.RoomNumber,
                    x.PaymentMonth,
                    x.PaymentYear,
                    x.Amount,
                    x.PaymentStatus
                }).ToList();

            return Json(data, JsonRequestBehavior.AllowGet);
        }

        // 🔹 Get Students (FOR DROPDOWN)
        public JsonResult GetStudents()
        {
            var students = _studentRepo.GetAlll()
                .Include(x => x.Room) // ⭐ IMPORTANT
                .Select(x => new
                {
                    x.StudentId,
                    x.FullName,
                    Room = x.Room.RoomNumber
                }).ToList();

            return Json(students, JsonRequestBehavior.AllowGet);
        }

        // 🔹 SAVE PAYMENT
        [HttpPost]
        public JsonResult Save(Payment model)
        {
            model.CreatedDate = DateTime.Now;
            model.PaymentDate = DateTime.Now;

            _repo.Insert(model);

            return Json(true);
        }


        // 🔹 VIEW PAYMENT
        public ActionResult View(int id)
        {
            var data = _repo.GetAll()
                .Include(x => x.Student)
                .Include(x => x.Student.Room)
                .FirstOrDefault(x => x.PaymentId == id);

            if (data == null)
            {
                return HttpNotFound();
            }

            return View(data);
        }

        public ActionResult Receipt(int id)
        {
            var data = _repo.GetAll()
                .Include(x => x.Student)
                .FirstOrDefault(x => x.PaymentId == id);

            return View(data);
        }
    }
}