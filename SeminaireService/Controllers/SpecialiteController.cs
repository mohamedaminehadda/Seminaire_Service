using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace SeminaireService.Controllers
{
    public class SpecialiteController : Controller
    {
        // GET: SpecialiteController
        public ActionResult Index()
        {
            return View();
        }

        // GET: SpecialiteController/Details/5
        public ActionResult Details(int id)
        {
            return View();
        }

        // GET: SpecialiteController/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: SpecialiteController/Create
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

        // GET: SpecialiteController/Edit/5
        public ActionResult Edit(int id)
        {
            return View();
        }

        // POST: SpecialiteController/Edit/5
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

        // GET: SpecialiteController/Delete/5
        public ActionResult Delete(int id)
        {
            return View();
        }

        // POST: SpecialiteController/Delete/5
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
