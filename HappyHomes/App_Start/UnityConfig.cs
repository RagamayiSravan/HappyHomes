using HappyHomes.Data;
using HappyHomes.Data.Interface;
using HappyHomes.Data.Repository;
using HappyHomes.Data.Repository.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Unity;

namespace HappyHomes.App_Start
{
    public static class UnityConfig
    {
        public static void RegisterComponents()
        {
            var container = new UnityContainer();
            container.RegisterType<GeneralContext>();

            container.RegisterType<IUserRepository, UserRepository>();

            container.RegisterType<IStudentRepository, StudentRepository>();

            container.RegisterType<IRoomRepository, RoomRepository>();

            container.RegisterType<IPaymentRepository, PaymentRepository>();
        }
    }
}