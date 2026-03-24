using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Universidad.Models;

namespace Universidad.Controllers
{
    /// <summary>
    /// Controller de Profesor.
    /// Responsabilidad:
    /// - Recibir requests HTTP (GET/POST)
    /// - Validar ModelState
    /// - Llamar al Service (DbContext) para persistir/consultar datos
    /// - Devolver Views (Create / Index / Edit)
    /// </summary>
    public class ProfesorController : Controller
    {
        // Acceso a datos 
        private Service services;

        // Constructor: inicializa el contexto (mismo estilo que CursoController)
        public ProfesorController()
        {
            services = new Service();
        }

        // GET: /Profesor
        // Mostrar la lista de profesores
        public ActionResult Index()
        {
            var profesores = services.mostrarProfesor();
            return View(profesores);
        }

        // GET: /Profesor/Create
        // Carga el formulario por primera vez
        public ActionResult Create()
        {
            return View();
        }

        // POST: /Profesor/Create
        // Recibe el formulario ya lleno y guarda en BD
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Profesor profe)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    services.agregarProfesor(profe);
                    return RedirectToAction("Index");
                }

                return View(profe);
            }
            catch
            {
                return View(profe);
            }
        }

        // ==========================
        // Edit 
        // ==========================

        // GET: ProfesorController
        public ActionResult Edit(int id)
        {
            var profeAnterior = services.buscarProfesor(id);
            return View(profeAnterior);
        }

        // POST: ProfesorController
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(Profesor profe)
        {
            try
            {
                if (ModelState.IsValid)
                    services.actualizarProfesor(profe);

                return RedirectToAction("Index");
            }
            catch
            {
                return View(profe);
            }
        }

        // ==========================
        // Delete 
        // ==========================

        // GET: ProfesorController/Delete/5
        public ActionResult Delete(int id)
        {
            try
            {
                services.eliminarProfesor(id);
                return RedirectToAction("Index");
            }
            catch (Exception)
            {
                return RedirectToAction("Index");
            }
        }

        // POST: ProfesorController/Delete/5 (plantilla, igual que Curso)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id, IFormCollection collection) => RedirectToAction(nameof(Index));
    }
}