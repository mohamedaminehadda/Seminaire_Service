using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace SeminaireService.Controllers
{
    public class SeminaireController : Controller
    {
        // GET: SeminaireController
        public ActionResult Index()
        {
            return View();
        }

        // GET: SeminaireController/Details/5
        public ActionResult Details(int id)
        {
            return View();
        }

        // GET: SeminaireController/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: SeminaireController/Create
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

        // GET: SeminaireController/Edit/5
        public ActionResult Edit(int id)
        {
            return View();
        }

        // POST: SeminaireController/Edit/5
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

        // GET: SeminaireController/Delete/5
        public ActionResult Delete(int id)
        {
            return View();
        }

        // POST: SeminaireController/Delete/5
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
