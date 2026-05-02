using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace SmartLeaveManagementSystem.Models
{
    public class Leave
    {
        public int LeaveId { get; set; }
        public int EmployeeId { get; set; }

        public DateTime FromDate { get; set; }
        public DateTime ToDate { get; set; }

        public string Reason { get; set; }
        public string Status { get; set; }
        public string AdminComment { get; set; }

        public virtual Employee Employee { get; set; }
    }
}