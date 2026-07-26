using HappyHomes.Data.Entities;
using HappyHomes.Data.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HappyHomes.Data.Repository
{
    public class PaymentRepository : IPaymentRepository
    {
        private readonly GeneralContext _context;

        public PaymentRepository()
        {
            _context = new GeneralContext();
        }

        public IQueryable<Payment> GetAll()
        {
            return _context.Payments;
        }

        public void Insert(Payment payment)
        {
            _context.Payments.Add(payment);
            _context.SaveChanges();
        }
    }
}
