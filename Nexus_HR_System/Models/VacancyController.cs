using System;
using System.Linq;
using System.Web.Mvc;
using Nexus_HR_System.Models; 
namespace Nexus_HR_System.Controllers
{
    public class VacancyController : Controller
    {
        private Nexus_HR_DBEntities1 db = new Nexus_HR_DBEntities1(); // Jo Entity Framework ka naam hai wahi rakhein

        // GET: Vacancy/Create
        public ActionResult Create()
        {
            if (Session["EmployeeNo"] == null)
            {
                return RedirectToAction("Login", "Account");
            }

 
            ViewBag.Department_Id = new SelectList(db.Departments, "Department_Id", "Department_Name");
            return View();
        }

        // POST: Vacancy/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Vacancy vacancy)
        {
            if (Session["EmployeeNo"] == null)
            {
                return RedirectToAction("Login", "Account");
            }

            vacancy.Date_Created = DateTime.Today;
            vacancy.Status = "Open";
            vacancy.Owned_By = Session["EmployeeNo"].ToString();

            var lastVacancy = db.Vacancies.OrderByDescending(v => v.Vacancy_Id).FirstOrDefault();
            if (lastVacancy == null)
            {
                vacancy.Vacancy_Id = "V0001";
            }
            else
            {
                int lastIdNumber = int.Parse(lastVacancy.Vacancy_Id.Substring(1));
                vacancy.Vacancy_Id = "V" + (lastIdNumber + 1).ToString("D4");
            }

            
            ModelState.Remove("Vacancy_Id");

            if (ModelState.IsValid)
            {
                try
                {
                    db.Vacancies.Add(vacancy);
                    db.SaveChanges();

                    TempData["SuccessMessage"] = "Vacancy created successfully!";
                    return RedirectToAction("Dashboard", "Account");
                }
                catch (System.Data.Entity.Validation.DbEntityValidationException dbEx)
                {
    
                    foreach (var validationErrors in dbEx.EntityValidationErrors)
                    {
                        foreach (var validationError in validationErrors.ValidationErrors)
                        {
                            ModelState.AddModelError("", string.Format("Property: {0} Error: {1}",
                                validationError.PropertyName, validationError.ErrorMessage));
                        }
                    }
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", "Database Error: " + ex.Message);
                }
            }

            ViewBag.Department_Id = new SelectList(db.Departments, "Department_Id", "Department_Name", vacancy.Department_Id);
            return View(vacancy);
        }

        public ActionResult Index()
        {
            if (Session["EmployeeNo"] == null)
            {
                return RedirectToAction("Login", "Account");
            }

 
            var vacancies = db.Vacancies.Include("Department").ToList();
            return View(vacancies);
        }

  
        public ActionResult EditStatus(string id)
        {
            if (Session["EmployeeNo"] == null)
            {
                return RedirectToAction("Login", "Account");
            }

            var vacancy = db.Vacancies.Find(id);
            if (vacancy == null)
            {
                return HttpNotFound();
            }

            if (vacancy.Owned_By != Session["EmployeeNo"].ToString())
            {
                TempData["ErrorMessage"] = "You cannot edit a vacancy that is not owned by you!";
                return RedirectToAction("Index");
            }

  
            if (vacancy.Status == "Close")
            {
                TempData["ErrorMessage"] = "Once closed, a vacancy cannot be modified!";
                return RedirectToAction("Index");
            }

            return View(vacancy);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult EditStatus(string Vacancy_Id, string Status)
        {
            var vacancy = db.Vacancies.Find(Vacancy_Id);
            if (vacancy != null)
            {
     
                vacancy.Status = Status;
                db.SaveChanges();
                TempData["SuccessMessage"] = "Vacancy status updated successfully!";
            }
            return RedirectToAction("Index");
        }
        // GET: Vacancy/Edit/V0001
        public ActionResult Edit(string id)
        {
            if (Session["EmployeeNo"] == null)
            {
                return RedirectToAction("Login", "Account");
            }

            if (string.IsNullOrEmpty(id))
            {
                return new HttpStatusCodeResult(System.Net.HttpStatusCode.BadRequest);
            }

            // Database se us vacancy ka data nikal rahe hain jise edit karna hai
            Vacancy vacancy = db.Vacancies.Find(id);

            if (vacancy == null)
            {
                return HttpNotFound();
            }

            return View(vacancy);
        }

        // POST: Vacancy/Edit/V0001
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(Vacancy vacancy)
        {
            if (Session["EmployeeNo"] == null)
            {
                return RedirectToAction("Login", "Account");
            }

            if (ModelState.IsValid)
            {
                try
                {
                    db.Entry(vacancy).State = System.Data.Entity.EntityState.Modified;
                    db.SaveChanges();

                    TempData["SuccessMessage"] = "Vacancy updated successfully!";
                    return RedirectToAction("Index");
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", "Unable to save changes. Error: " + ex.Message);
                }
            }
            return View(vacancy);
        }
        // GET: Vacancy/Details/V0001
        public ActionResult Details(string id)
        {
            if (Session["EmployeeNo"] == null)
            {
                return RedirectToAction("Login", "Account");
            }

            if (string.IsNullOrEmpty(id))
            {
                return new HttpStatusCodeResult(System.Net.HttpStatusCode.BadRequest);
            }

            // Database se sirf clicked vacancy ka data nikal rahe hain
            Vacancy vacancy = db.Vacancies.Find(id);

            if (vacancy == null)
            {
                return HttpNotFound();
            }

            return View(vacancy);
        }
    }


}
