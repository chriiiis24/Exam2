using System;
using Microsoft.AspNetCore.Mvc;
using ReservasLabs.Data;
using ReservasLabs.Models;

namespace ReservasLabs.Controllers
{
    public class ReservasController : Controller
    {
        // Campo privado para acceder al repositorio en memoria
        private readonly ReservaRepository _reservaRepository;

        // El repositorio llega por inyección de dependencias (lo registramos en Program.cs)
        public ReservasController(ReservaRepository reservaRepository)
        {
            _reservaRepository = reservaRepository;
        }

        // GET: /Reservas/Index
        // Muestra el listado de reservas
        [HttpGet]
        public IActionResult Index()
        {
            var reservas = _reservaRepository.ObtenerReservas();
            return View(reservas); // se la pasaremos a la vista Index
        }

        // GET: /Reservas/Crear
        // Muestra el formulario vacío para registrar una reserva
        [HttpGet]
        public IActionResult Crear()
        {
            // Opcional: prellenar la fecha con el día de hoy
            var modelo = new Reserva
            {
                FechaReserva = DateTime.Today
            };

            return View(modelo);
        }

        // POST: /Reservas/Crear
        // Recibe los datos del formulario, valida y guarda
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Crear(Reserva reserva)
        {
            // 1) Validaciones de DataAnnotations (Required, Email, Regex, etc.)
            if (!ModelState.IsValid)
            {
                return View(reserva);
            }

            // 2) Validación manual: la fecha no puede ser pasada
            if (reserva.FechaReserva.Date < DateTime.Today)
            {
                ModelState.AddModelError(
                    nameof(reserva.FechaReserva),
                    "La fecha de la reserva no puede ser anterior a hoy.");
            }

            // 3) Validación manual: HoraFin debe ser mayor que HoraInicio
            if (reserva.HoraFin <= reserva.HoraInicio)
            {
                ModelState.AddModelError(
                    nameof(reserva.HoraFin),
                    "La hora de fin debe ser mayor que la hora de inicio.");
            }

            // 4) Validación manual: código de reserva único
            if (_reservaRepository.CodigoExiste(reserva.CodigoReserva))
            {
                ModelState.AddModelError(
                    nameof(reserva.CodigoReserva),
                    "El código de reserva ya existe. Debe ser único.");
            }

            // Si alguna validación manual agregó errores, volvemos al formulario
            if (!ModelState.IsValid)
            {
                return View(reserva);
            }

            // 5) Si todo es válido, guardamos la reserva en la lista en memoria
            _reservaRepository.AgregarReserva(reserva);

            // Mensaje opcional de éxito para mostrar en el Index
            TempData["Mensaje"] = "Reserva registrada correctamente.";

            // 6) Redirigimos al listado para aplicar el patrón POST-Redirect-GET
            return RedirectToAction(nameof(Index));
        }
    }
}