using Microsoft.AspNetCore.Mvc;
using Actividad4LengProg3.Models;
using System.Collections.Generic;
using System.Linq;

namespace Actividad4LengProg3.Controllers
{
    public class CarrerasController : Controller
    {
        private static List<CarreraViewModel> carreras = new List<CarreraViewModel>();

        public IActionResult Index()
        {
            return View(carreras);
        }

        public IActionResult Crear()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Crear(CarreraViewModel model)
        {
            if (ModelState.IsValid)
            {
                carreras.Add(model);
                return RedirectToAction("Index");
            }
            return View(model);
        }

        public IActionResult Editar(string codigo)
        {
            var carrera = carreras.FirstOrDefault(c => c.Codigo == codigo);
            if (carrera == null)
                return NotFound();

            return View(carrera);
        }

        [HttpPost]
        public IActionResult Editar(CarreraViewModel model)
        {
            if (ModelState.IsValid)
            {
                var existente = carreras.FirstOrDefault(c => c.Codigo == model.Codigo);
                if (existente != null)
                {
                    existente.Nombre = model.Nombre;
                    existente.CantidadCreditos = model.CantidadCreditos;
                    existente.CantidadMaterias = model.CantidadMaterias;
                }
                return RedirectToAction("Index");
            }
            return View(model);
        }

        public IActionResult Eliminar(string codigo)
        {
            var carrera = carreras.FirstOrDefault(c => c.Codigo == codigo);
            if (carrera != null)
                carreras.Remove(carrera);

            return RedirectToAction("Index");
        }
    }
}
