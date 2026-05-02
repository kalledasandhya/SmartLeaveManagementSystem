using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;

namespace SmartLeaveManagementSystem.Models
{
    public class AppDbContext: DbContext
    {
        public AppDbContext() : base("MyConn") { }

        public DbSet<Employee> Employees { get; set; }
        public DbSet<Leave> Leaves { get; set; }
    }
}
