using ControlEscolar.Api.Data;
using ControlEscolar.Api.Dtos;
using ControlEscolar.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ControlEscolar.Api.Controllers;

[ApiController]
[Route("api/v1/calificaciones")]
[Produces("application/json")]
public class CalificacionesController(ControlEscolarContext db) : ControllerBase
{
    /// <summary>Lista todas las calificaciones de un alumno.</summary>
    /// <param name="alumnoId">Id interno del alumno.</param>
    /// <response code="200">Calificaciones del alumno. Lista vacía si no hay ninguna.</response>
    /// <response code="404">El alumno no existe.</response>
    [HttpPost]
    [ProducesResponseType(typeof(CalificacionDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<CalificacionDto>> Registrar(CalificacionGuardarDto datos)
    {
       if (!await db.Alumnos.AnyAsync(a => a.Id == datos.AlumnoId)) return Error(StatusCodes.Status404NotFound, "El alumno no existe.");

       var materia = await db.Materias.FindAsync(datos.MateriaId);
       if (materia is null) return Error(StatusCodes.Status404NotFound, "La materia no existe.");

       var repetida = await db.Calificaciones.AnyAsync(c => c.AlumnoId == datos.AlumnoId && c.MateriaId == datos.MateriaId && c.Periodo == datos.Periodo);
       if (repetida) return Error(StatusCodes.Status409Conflict, "Ya existe una calificación para ese alumno, materia y periodo.");

       var calificacion = new Calificacion
       {
           AlumnoId = datos.AlumnoId,
           MateriaId = datos.MateriaId,
           Periodo = datos.Periodo,
           Valor = datos.Valor,
           Materia = materia,
       };
       db.Calificaciones.Add(calificacion);
       await db.SaveChangesAsync();
       return StatusCode(StatusCodes.Status201Created, calificacion.ADto());
    }
    private ObjectResult Error(int statusCode, string mensaje) =>
        Problem(detail: mensaje, statusCode: statusCode, title: "Error al registrar calificación");
}
