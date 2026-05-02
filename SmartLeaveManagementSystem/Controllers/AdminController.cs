using System.Linq;
using System.Web.Mvc;
using SmartLeaveManagementSystem.Models;

namespace SmartLeaveManagementSystem.Controllers
{
    public class AdminController : Controller
    {
        AppDbContext db = new AppDbContext();

        public ActionResult Dashboard()
        {
            var leaves = db.Leaves.ToList();
            return View(leaves);
        }

        public ActionResult Approve(int id)
        {
            var leave = db.Leaves.Find(id);
            leave.Status = "Approved";
            leave.AdminComment = "Approved by Admin";

            db.SaveChanges();

            return RedirectToAction("Dashboard");
        }

        public ActionResult Reject(int id)
        {
            var leave = db.Leaves.Find(id);
            leave.Status = "Rejected";
            leave.AdminComment = "Rejected by Admin";

            db.SaveChanges();

            return RedirectToAction("Dashboard");
        }
    }
}