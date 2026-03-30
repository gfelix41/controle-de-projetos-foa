using Microsoft.AspNetCore.Mvc;
using academico.Models;
using academico.Repositories;

namespace academico.Controllers
{
    public class ProjetoController : Controller
    {
        private readonly IProjetoRepository _repository;

        public ProjetoController(IProjetoRepository repository)
        {
            _repository = repository;
        }

        public IActionResult Index()
        {
            return View(_repository.GetAll());
        }

        public IActionResult Create()
        {
            
            return View(new Projeto { Ano = System.DateTime.Now.Year });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Projeto projeto)
        {
            if (ModelState.IsValid)
            {
                _repository.Add(projeto);
                return RedirectToAction(nameof(Index));
            }
            return View(projeto);
        }

        public IActionResult Edit(int id)
        {
            var projeto = _repository.GetById(id);
            if (projeto == null) return NotFound();
            return View(projeto);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, Projeto projeto)
        {
            if (id != projeto.Id) return NotFound();

            if (ModelState.IsValid)
            {
                _repository.Update(projeto);
                return RedirectToAction(nameof(Index));
            }
            return View(projeto);
        }

        public IActionResult Delete(int id)
        {
            var projeto = _repository.GetById(id);
            if (projeto == null) return NotFound();
            return View(projeto);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            _repository.Delete(id);
            return RedirectToAction(nameof(Index));
        }
    }
}
