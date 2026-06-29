using System;
using System.Linq;
using System.Web.Mvc;
using Nexus_HR_System.Models;

namespace Nexus_HR_System.Controllers
{
    public class MappingController : Controller
    {
        private Nexus_HR_DBEntities1 db = new Nexus_HR_DBEntities1();

        public ActionResult Create()
        {
            if (Session["EmployeeNo"] == null)
            {
                return RedirectToAction("Login", "Account");
            }


            var openVacancies = db.Vacancies.Where(v => v.Status == "Open").ToList();

            ViewBag.Vacancy_Id = new SelectList(openVacancies, "Vacancy_Id", "Vacancy_Title");
            ViewBag.Applicant_Id = new SelectList(db.Applicants, "Applicant_Id", "Applicant_Name");

            return View();
        }

        // POST: Mapping/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Applicant_Vacancy mapping)
        {
            if (Session["EmployeeNo"] == null)
            {
                return RedirectToAction("Login", "Account");
            }

            if (ModelState.IsValid)
            {

                db.Applicant_Vacancy.Add(mapping);
                db.SaveChanges();

                TempData["SuccessMessage"] = "Applicant successfully mapped to the Vacancy!";
                return RedirectToAction("Dashboard", "Account");
            }

            var openVacancies = db.Vacancies.Where(v => v.Status == "Open").ToList();
            ViewBag.Vacancy_Id = new SelectList(openVacancies, "Vacancy_Id", "Vacancy_Title", mapping.Vacancy_Id);
            ViewBag.Applicant_Id = new SelectList(db.Applicants, "Applicant_Id", "Applicant_Name", mapping.Applicant_Id);
            return View(mapping);
        }
    }
}