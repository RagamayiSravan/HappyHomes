using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace HappyHomes.Data.Entities
{
    public class Student
    {
        public int StudentId { get; set; }

        public string FullName { get; set; }

        // Use only ONE phone field (recommended: StudentPhone)
        public string StudentPhone { get; set; }

        public string Address { get; set; }

        public int RoomId { get; set; }

        public DateTime JoinDate { get; set; }

        public DateTime? LeaveDate { get; set; }

        public bool IsActive { get; set; }

        public DateTime CreatedDate { get; set; }

        // New Fields
        public string MotherName { get; set; }

        public string FatherName { get; set; }

        public string MotherPhone { get; set; }

        public string FatherPhone { get; set; }

        public string PermanentAddress { get; set; }

        public string Guardian { get; set; }

        public string AadharCardNumber { get; set; }

        // Navigation Property
        public virtual Room Room { get; set; }
    }
}
