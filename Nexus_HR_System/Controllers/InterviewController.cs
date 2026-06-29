using System;
using System.Linq;
using System.Web.Mvc;
using Nexus_HR_System.Models;

namespace Nexus_HR_System.Controllers
{
    public class InterviewController : Controller
    {
        private Nexus_HR_DBEntities1 db = new Nexus_HR_DBEntities1();


        public ActionResult Create()
        {
            if (Session["EmployeeNo"] == null)
            {
                return RedirectToAction("Login", "Account");
            }


            var mappings = db.Applicant_Vacancy.ToList();
            var mappingItems = mappings.Select(m => new {
                Id = m.Applicant_Id + "|" + m.Vacancy_Id,
                Text = "Applicant: " + m.Applicant_Id + " - Job: " + m.Vacancy_Id
            }).ToList();
            ViewBag.MappingList = new SelectList(mappingItems, "Id", "Text");

           
            var employees = db.Employees.ToList();

            
            var interviewerItems = employees.Select(e => new SelectListItem
            {
                Value = Session["EmployeeNo"].ToString(), 
                Text = "Interviewer (ID: " + Session["EmployeeNo"].ToString() + ")"
            }).ToList();

            ViewBag.InterviewerList = new SelectList(interviewerItems, "Value", "Text");

            return View();
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Interview interview, string SelectedMapping)
        {
            if (Session["EmployeeNo"] == null)
            {
                return RedirectToAction("Login", "Account");
            }

            if (!string.IsNullOrEmpty(SelectedMapping))
            {
                var ids = SelectedMapping.Split('|');
                interview.Applicant_Id = ids[0];
                interview.Vacancy_Id = ids[1];
            }

            ModelState.Remove("Applicant_Id");
            ModelState.Remove("Vacancy_Id");

            if (ModelState.IsValid)
            {
                try
                {
                    db.Interviews.Add(interview);
                    db.SaveChanges();

                    TempData["SuccessMessage"] = "Interview Scheduled Successfully!";
                    return RedirectToAction("Dashboard", "Account");
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", "Database Error: " + ex.Message);
                }
            }

     
            var mappings = db.Applicant_Vacancy.ToList();
            var mappingItems = mappings.Select(m => new {
                Id = m.Applicant_Id + "|" + m.Vacancy_Id,
                Text = "Applicant ID: " + m.Applicant_Id + " - Vacancy ID: " + m.Vacancy_Id
            }).ToList();
            ViewBag.MappingList = new SelectList(mappingItems, "Id", "Text", SelectedMapping);

            var employees = db.Employees.ToList();
            var interviewerItems = employees.Select(e => new SelectListItem
            {
                Value = Session["EmployeeNo"].ToString(),
                Text = "Interviewer"
            }).ToList();
            ViewBag.InterviewerList = new SelectList(interviewerItems, "Value", "Text");

            return View(interview);
        }


        public ActionResult Index()
        {
            if (Session["EmployeeNo"] == null)
            {
                return RedirectToAction("Login", "Account");
            }

            var interviews = db.Interviews.ToList();

            return View(interviews);
        }

        // POST: Interview/UpdateStatus
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult UpdateStatus(string applicantId, string vacancyId, string newStatus)
        {
            if (Session["EmployeeNo"] == null)
            {
                return RedirectToAction("Login", "Account");
            }

            if (Session["Department_Id"]?.ToString() == "D0002")
            {
                TempData["ErrorMessage"] = "You are not authorized to change the status.";
                return RedirectToAction("Index");
            }

            try
            {
                db.Configuration.ValidateOnSaveEnabled = false;

                // 🌟 1. UPDATE IN APPLICANTS TABLE
                var applicant = db.Applicants.FirstOrDefault(a => a.Applicant_Id == applicantId);
                if (applicant != null)
                {
                    applicant.Status = newStatus;
                    var entryApp = db.Entry(applicant);
                    entryApp.State = System.Data.Entity.EntityState.Unchanged;
                    entryApp.Property(a => a.Status).IsModified = true;
                }

                // 🌟 2. UPDATE IN INTERVIEWS TABLE (Taake employee ko bhi live dikhe!)
                var interview = db.Interviews.FirstOrDefault(i => i.Applicant_Id == applicantId && i.Vacancy_Id == vacancyId);
                if (interview != null)
                {
                    // Agar aapke Interview table mein column ka naam Status hai:
                    try
                    {
                        var statusProp = interview.GetType().GetProperty("Status") ?? interview.GetType().GetProperty("Interview_Status");
                        if (statusProp != null)
                        {
                            statusProp.SetValue(interview, newStatus, null);
                            var entryInt = db.Entry(interview);
                            entryInt.State = System.Data.Entity.EntityState.Modified;
                        }
                    }
                    catch { }
                }

                db.SaveChanges();
                db.Configuration.ValidateOnSaveEnabled = true;

                TempData["SuccessMessage"] = "Status updated successfully to: " + newStatus;
            }
            catch (Exception ex)
            {
                string innerMessage = ex.InnerException != null ? ex.InnerException.Message : ex.Message;
                TempData["ErrorMessage"] = "Database Error: " + innerMessage;
            }

            return RedirectToAction("Index");
        }
    }
}