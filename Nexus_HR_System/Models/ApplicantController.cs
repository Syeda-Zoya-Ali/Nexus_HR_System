using System;
using System.Linq;
using System.Web.Mvc;
using Nexus_HR_System.Models; 

namespace Nexus_HR_System.Controllers
{
    public class ApplicantController : Controller
    {
        private Nexus_HR_DBEntities1 db = new Nexus_HR_DBEntities1();


        public ActionResult Create()
        {
            if (Session["EmployeeNo"] == null)
            {
                return RedirectToAction("Login", "Account");
            }
            return View();
        }

        // POST: Applicant/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Applicant applicant)
        {
            if (Session["EmployeeNo"] == null)
            {
                return RedirectToAction("Login", "Account");
            }

            if (ModelState.IsValid)
            {
           
                applicant.Date_Created = DateTime.Today;

               
                applicant.Status = null;

              
                var lastApplicant = db.Applicants.OrderByDescending(a => a.Applicant_Id).FirstOrDefault();
                if (lastApplicant == null)
                {
                    applicant.Applicant_Id = "A0001";
                }
                else
                {
                    int lastIdNumber = int.Parse(lastApplicant.Applicant_Id.Substring(1));
                    applicant.Applicant_Id = "A" + (lastIdNumber + 1).ToString("D4");
                }

                try
                {
                    db.Applicants.Add(applicant);
                    db.SaveChanges();

                    TempData["SuccessMessage"] = "Applicant registered successfully! ID: " + applicant.Applicant_Id;
                    return RedirectToAction("Dashboard", "Account");
                }
                catch (Exception ex)
                {
                
                    ModelState.AddModelError("", "Database Constraint Error: " + ex.Message);
                }
            }

            return View(applicant);
        }

         
    }
}