using System;
using System.Collections.Generic;
using System.Text;

namespace NailsTurnos.BD.Datos.Entity
{
    public class Servicio : EntityBase
    {
        public string Nombre { get; set; }
        public int Duracion { get; set; }
        public decimal Precio { get; set; }

        // Un cliente puede tener varios turnos, pero cada turno solo puede tener un cliente
        public List<Turno> Turnos { get; set; }
    }
}
