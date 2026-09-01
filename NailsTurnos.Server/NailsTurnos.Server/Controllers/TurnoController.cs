using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NailsTurnos.BD.Datos;
using NailsTurnos.BD.Datos.Entity;
using NailsTurnos.Shared.DTO;

namespace NailsTurnos.Server.Controllers
{
    [ApiController]
    [Route("api/turno")]

    public class TurnoController : ControllerBase
    {
        private readonly AppDbContext context;

        public TurnoController(AppDbContext context)
        {
            this.context = context;
        }

        [HttpPost("reservar")]
        public async Task<IActionResult> ReservarTurno(TurnoDTO turnoDTO)
        {
            var cliente = await context.Clientes.FindAsync(turnoDTO.IdCliente);

            if (cliente == null)
            {
                return NotFound("El cliente no existe.");
            }

            var servicio = await context.Servicios.FindAsync(turnoDTO.IdServicio);

            if (servicio == null)
            {
                return NotFound("El servicio no existe.");
            }

            var turnoExistente = await context.Turnos
                .FirstOrDefaultAsync(t =>
                    t.Fecha == turnoDTO.Fecha &&
                    t.Hora == turnoDTO.Hora);

            if (turnoExistente != null)
            {
                return BadRequest("El horario seleccionado no está disponible.");
            }

            var turno = new Turno
            {
                IdCliente = turnoDTO.IdCliente,
                IdServicio = turnoDTO.IdServicio,
                Fecha = turnoDTO.Fecha,
                Hora = turnoDTO.Hora,
                Estado = "Pendiente de confirmación",
                Adelanto = servicio.Precio * 0.30m
            };

            context.Turnos.Add(turno);
            await context.SaveChangesAsync();

            return Ok(turno);
        }

        [HttpGet("fecha")]
        public async Task<IActionResult> ObtenerTurnosPorFecha(DateTime fecha)
        {
            var turnos = await context.Turnos
                .Where(t => t.Fecha == fecha)
                .ToListAsync();

            return Ok(turnos);
        }
    }
}