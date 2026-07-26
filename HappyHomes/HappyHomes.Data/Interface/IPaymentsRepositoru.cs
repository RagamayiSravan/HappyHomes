using HappyHomes.Data.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HappyHomes.Data.Interface
{
    public interface IPaymentRepository
    {
        IQueryable<Payment> GetAll();
        void Insert(Payment payment);
    }
}
