using System;
using System.Collections.Generic;
using System.Linq;
using ReservasLabs.Models;

namespace ReservasLabs.Data
{
    /// <summary>
    /// Repositorio en memoria para gestionar las reservas de laboratorio.
    /// Mantiene una lista de Reserva mientras la aplicación esté en ejecución.
    /// </summary>
    public class ReservaRepository
    {
        // Lista en memoria donde se guardan todas las reservas
        private readonly List<Reserva> _reservas = new List<Reserva>();

        /// <summary>
        /// Devuelve todas las reservas registradas.
        /// </summary>
        public List<Reserva> ObtenerReservas()
        {
            return _reservas;
        }

        /// <summary>
        /// Agrega una nueva reserva a la lista.
        /// (La validación extra se hará en el controlador usando este repositorio).
        /// </summary>
        public void AgregarReserva(Reserva reserva)
        {
            _reservas.Add(reserva);
        }

        /// <summary>
        /// Indica si ya existe una reserva con el mismo código.
        /// Útil para validar que el CodigoReserva sea único.
        /// </summary>
        public bool CodigoExiste(string codigoReserva)
        {
            return _reservas.Any(r =>
                r.CodigoReserva.Equals(codigoReserva, StringComparison.OrdinalIgnoreCase));
        }
    }
}