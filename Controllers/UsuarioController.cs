using Microsoft.AspNetCore.Mvc;
using GestionUsuarios.Models;
using System;
using System.Collections.Generic;

namespace GestionUsuarios.Controllers
{
    public class UsuarioController : Controller
    {
        private readonly Service Service;

        public UsuarioController()
        {
            Service = new Service();
        }

        public ActionResult Index()
        {
            var lista = Service.MostrarUsuarios();
            if (lista == null)
            {
                lista = new List<Usuario>();
            }

            return View(lista);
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
                    Service.AgregarUsuario(usuario);
                    return RedirectToAction("Index");
                }

                return View(usuario);
            }
            catch (Exception)
            {
                return View(usuario);
            }
        }

        public ActionResult Edit(int usuarioId)
        {
            try
            {
                var usuarioBuscado = Service.BuscarUsuario(usuarioId);
                return View(usuarioBuscado);
            }
            catch
            {
                return RedirectToAction("Index");
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(Usuario usuario)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    Service.ActualizarUsuario(usuario);
                    return RedirectToAction("Index");
                }

                return View(usuario);
            }
            catch (Exception)
            {
                return View(usuario);
            }
        }

        public ActionResult Delete(int usuarioId)
        {
            try
            {
                var existe = Service.BuscarUsuario(usuarioId);
                if (existe != null)
                {
                    Service.EliminarUsuario(usuarioId);
                }

                return RedirectToAction("Index");
            }
            catch
            {
                return RedirectToAction("Index");
            }
        }

        // Busqueda por criterio de perfil
        [HttpGet]
        public ActionResult BuscarPorPerfil(string perfil)
        {
            if (string.IsNullOrEmpty(perfil))
            {
                return RedirectToAction("Index");
            }

            var lista = Service.FiltrarPorPerfil(perfil);
            return View("Index", lista);
        }

        // Busqueda por criterio de similitud de usuario (nombre)
        [HttpGet]
        public ActionResult BuscarPorUsuario(string texto)
        {
            if (string.IsNullOrEmpty(texto))
            {
                return RedirectToAction("Index");
            }

            var lista = Service.FiltrarPorSimilitudUsuario(texto);
            return View("Index", lista);
        }
    }
}
