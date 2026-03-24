using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Universidad.Models;

namespace Universidad.Controllers
{
    public class UsuarioController : Controller
    {
        private Service services;

        public UsuarioController()
        {
            services = new Service();
        }

        public ActionResult Index()
        {
            var usuarios = services.mostrarUsuario();
            return View(usuarios);
        }

        public ActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Usuario usuario)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    usuario.Password = SecurityHelper.HashPassword(usuario.Password);
                    services.agregarUsuario(usuario);
                    return RedirectToAction("Index");
                }

                return View(usuario);
            }
            catch
            {
                return View(usuario);
            }
        }

        public ActionResult Edit(int id)
        {
            var usuarioAnterior = services.buscarUsuario(id);
            usuarioAnterior.Password = "";
            return View(usuarioAnterior);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(Usuario usuario)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    var usuarioActual = services.buscarUsuario(usuario.Id);
                    usuario.Password = string.IsNullOrWhiteSpace(usuario.Password)
                        ? usuarioActual.Password
                        : SecurityHelper.HashPassword(usuario.Password);

                    services.actualizarUsuario(usuario);
                }

                return RedirectToAction("Index");
            }
            catch
            {
                return View(usuario);
            }
        }

        public ActionResult Delete(int id)
        {
            try
            {
                services.eliminarUsuario(id);
                return RedirectToAction("Index");
            }
            catch (Exception)
            {
                return RedirectToAction("Index");
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id, IFormCollection collection) => RedirectToAction(nameof(Index));
    }
}
