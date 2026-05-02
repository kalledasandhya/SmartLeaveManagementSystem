using SmartLeaveManagementSystem.Models;
using SmartLeaveManagementSystem.Models;
using System;
using System.Linq;
using System.Web.Mvc;

public class EmployeeController : Controller
{
    AppDbContext db = new AppDbContext();

    // 🔹 Register Page
    public ActionResult Register()
    {
        return View();
    }

    [HttpPost]
    public ActionResult Register(Employee emp)
    {
        db.Employees.Add(emp);
        db.SaveChanges();
        return RedirectToAction("Login");
    }

    // 🔹 Login Page
    public ActionResult Login()
    {
        return View();
    }

    [HttpPost]
    public ActionResult Login(string email, string password)
    {
        var user = db.Employees
            .FirstOrDefault(x => x.Email == email && x.Password == password);

        if (user != null)
        {
            Session["UserId"] = user.Id;
            Session["Role"] = user.Role;

            return RedirectToAction("ApplyLeave");
        }

        ViewBag.Message = "Invalid Login";
        return View();
    }

    //Apply Leave

    public ActionResult ApplyLeave()
    {
        return View();
    }

    [HttpPost]
    public ActionResult ApplyLeave(Leave leave)
    {
        try
        {
            leave.EmployeeId = Convert.ToInt32(Session["UserId"]);
            leave.Status = "Pending";
            leave.AdminComment = "";

            db.Leaves.Add(leave);
            db.SaveChanges();

            return RedirectToAction("MyLeaves");
        }
        catch (Exception ex)
        {
            return Content(ex.InnerException?.InnerException?.Message ?? ex.Message);
        }
    }
    // 🔹 Employee Leaves Page
    public ActionResult MyLeaves()
    {
        int id = (int)Session["UserId"];

        var leaves = db.Leaves.Where(x => x.EmployeeId == id).ToList();
        return View(leaves);
    }
}