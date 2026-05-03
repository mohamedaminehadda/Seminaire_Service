using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace SeminaireService.Controllers
{
    public class UniversitaireController : Controller
    {
        // GET: UniversitaireController
        public ActionResult Index()
        {
            return View();
        }

        // GET: UniversitaireController/Details/5
        public ActionResult Details(int id)
        {
            return View();
        }

        // GET: UniversitaireController/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: UniversitaireController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: UniversitaireController/Edit/5
        public ActionResult Edit(int id)
        {
            return View();
        }

        // POST: UniversitaireController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: UniversitaireController/Delete/5
        public ActionResult Delete(int id)
        {
            return View();
        }

        // POST: UniversitaireController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id, IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }
    }
}
