using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Universidad.Models;

namespace Universidad.Controllers
{
    /// <summary>
    /// Controller de Curso.
    /// Maneja las pantallas (Views) para crear y listar cursos.
    /// </summary>
    public class CursoController : Controller
    {
        // Acceso a datos (EF6 DbContext)
        private Service services;

        // Constructor: inicializa el contexto
        public CursoController()
        {
            services = new Service();
        }

        // GET: /Curso
        // Muestra la lista de cursos
        public ActionResult Index()
        {
            var cursos = services.mostrarCurso();
            return View(cursos);
        }

        // GET: /Curso/Create
        // Carga el formulario de creación
        public ActionResult Create()
        {
            return View();
        }

        // POST: /Curso/Create
        // Recibe el formulario y guarda en BD
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Curso cursito)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    services.agregarCurso(cursito);
                    return RedirectToAction("Index");
                }

                // Si hay errores, se vuelve a mostrar el formulario con mensajes
                return View(cursito);
            }
            catch
            {
                return View(cursito);
            }
        }

        // GET: CursoController/Edit/5
        public ActionResult Edit(int id)
        {
            var cursoAnterior = services.buscarCurso(id);
            return View(cursoAnterior);
        }

        // POST: CursoController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(Curso cursito)
        {
            try
            {
                if (ModelState.IsValid)
                    services.actualizarCurso(cursito);
                return RedirectToAction("Index");
            }
            catch
            {
                return View();
            }
        }

        // Nota:
        // Los métodos Details/Edit/Delete están creados como plantilla.
        // Si los vas a usar, hay que implementar la lógica en Service y crear sus Views.
        public ActionResult Details(int id) => View();

        // GET: CursoController/Delete/5
        public ActionResult Delete(int id)
        {
            try
            {
                services.eliminarCurso(id);
                return RedirectToAction("Index");
            }
            catch (Exception)
            {
                return RedirectToAction("Index");
            }
        }

        // POST: CursoController/Delete/5


        // POST: CursoController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id, IFormCollection collection) => RedirectToAction(nameof(Index));
    }
}
