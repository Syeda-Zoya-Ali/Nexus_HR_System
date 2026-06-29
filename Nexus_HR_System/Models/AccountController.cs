using System.Linq;
using System.Web.Mvc;
using Nexus_HR_System.Models;
using Nexus_HR_System;


namespace Nexus_HR_System.Controllers
{
    public class AccountController : Controller
    {

        private Nexus_HR_DBEntities1 db = new Nexus_HR_DBEntities1();



        public ActionResult Login()
        {
            return View();
        }

  
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Login(LoginViewModel model)
        {
            if (ModelState.IsValid)
            {
           
                var user = db.Employees.FirstOrDefault(e => e.Employee_No == model.EmployeeNo && e.Password == model.Password);

                if (user != null)
                {
     
                    Session["EmployeeNo"] = user.Employee_No;
                    Session["EmployeeName"] = user.Employee_Name;
                    Session["DepartmentId"] = user.Department_Id;

                    return RedirectToAction("Dashboard", "Account");
                }
                else
                {

                    ModelState.AddModelError("", "Invalid Employee Number or Password.");
                }
            }

            return View(model);
        }

        public ActionResult Dashboard()
        {
 
            if (Session["EmployeeNo"] == null)
            {
                return RedirectToAction("Login", "Account");
            }

            return View();
        }
        // GET: Account/ChangePassword
        public ActionResult ChangePassword()
        {
            if (Session["EmployeeNo"] == null)
            {
                return RedirectToAction("Login", "Account");
            }
            return View();
        }

        // POST: Account/ChangePassword
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ChangePassword(string oldPassword, string newPassword, string confirmPassword)
        {
            if (Session["EmployeeNo"] == null)
            {
                return RedirectToAction("Login", "Account");
            }

            string empNum = Session["EmployeeNo"].ToString();

            if (string.IsNullOrEmpty(oldPassword) || string.IsNullOrEmpty(newPassword))
            {
                ViewBag.Error = "All fields are required.";
                return View();
            }

            if (newPassword != confirmPassword)
            {
                ViewBag.Error = "New password and confirmation password do not match.";
                return View();
            }

            var employee = db.Employees.FirstOrDefault(e => e.Employee_No == empNum);

            if (employee != null)
            {
                if (employee.Password != oldPassword)
                {
                    ViewBag.Error = "Current password is incorrect.";
                    return View();
                }

                // Password update karna
                employee.Password = newPassword;
                db.SaveChanges();

                ViewBag.Success = "Password changed successfully!";
            }
            else
            {
                ViewBag.Error = "User not found.";
            }

            return View();
        }
        public ActionResult Logout()
        {
            Session.Clear(); 
            return RedirectToAction("Login");
        }

        // GET: Account/Signup
        public ActionResult Signup()
        {
            return View();
        }

        // POST: Account/Signup
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Signup(string Employee_No, string Employee_Name, string Department_Id, string Password, string Email_Id)
        {
            if (ModelState.IsValid)
            {
                // Check karein ke kahin yeh Employee No pehle se toh register nahi hai
                var exists = db.Employees.Any(e => e.Employee_No == Employee_No);
                if (exists)
                {
                    ViewBag.Error = "This Employee Number is already registered!";
                    return View();
                }

                // Naya Employee object bana rahe hain (Database columns ke mutabik)
                var newEmployee = new Employee
                {
                    Employee_No = Employee_No,
                    Employee_Name = Employee_Name,
                    Department_Id = Department_Id, // D0001 for HR, D0002 for Technical
                    Password = Password,
                    Email_Id = Email_Id
                };

                db.Employees.Add(newEmployee);
                db.SaveChanges();

                TempData["SuccessMessage"] = "Registration successful! Please login.";
                return RedirectToAction("Login");
            }

            return View();
        }
    }

}
