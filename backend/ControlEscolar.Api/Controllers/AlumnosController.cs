using ControlEscolar.Api.Data;
using ControlEscolar.Api.Dtos;
using ControlEscolar.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ControlEscolar.Api.Controllers;

/// <summary>Operaciones CRUD de alumnos.</summary>
[ApiController]
[Route("api/v1/alumnos")]
[Produces("application/json")]
public class AlumnosController(ControlEscolarContext db) : ControllerBase
{
    /// <summary>Lista todos los alumnos ordenados por apellidos.</summary>
    /// <response code="200">Alumnos registrados. Lista vacía si no hay ninguno.</response>
    [HttpGet]
    [ProducesResponseType(typeof(List<AlumnoDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<List<AlumnoDto>>> Listar()
    {
        var alumnos = await db.Alumnos.AsNoTracking().OrderBy(a => a.Apellido).ToListAsync();
        return alumnos.Select(a => a.ADto()).ToList();
    }

    /// <summary>Busca un alumno por su id.</summary>
    /// <param name="id">Id interno del alumno.</param>
    /// <response code="200">Datos del alumno.</response>
    /// <response code="404">El alumno no existe.</response>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(AlumnoDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<AlumnoDto>> Obtener(int id)
    {
        var alumno = await db.Alumnos.FindAsync(id);
        if (alumno is null) return NoEncontrado();
        return alumno.ADto();
    }

    /// <summary>Registra un alumno nuevo.</summary>
    /// <param name="datos">Matrícula (8 dígitos), nombre, apellidos, correo, carrera y semestre (1-12).</param>
    /// <response code="201">Alumno creado. El encabezado Location apunta a él.</response>
    /// <response code="400">Algún campo no cumple el formato.</response>
    /// <response code="409">La matrícula o el correo ya están registrados.</response>
    [HttpPost]
    [ProducesResponseType(typeof(AlumnoDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<AlumnoDto>> Crear(AlumnoGuardarDto datos)
    {
        if (await ExisteDuplicado(datos, idExcluido: null)) return Duplicado();

        var alumno = new Alumno();
        datos.CopiarA(alumno);
        db.Alumnos.Add(alumno);
        await db.SaveChangesAsync();

        return CreatedAtAction(nameof(Obtener), new { id = alumno.Id }, alumno.ADto());
    }

    /// <summary>Reemplaza todos los datos de un alumno.</summary>
    /// <param name="id">Id interno del alumno.</param>
    /// <param name="datos">Los datos completos del alumno.</param>
    /// <response code="200">Alumno actualizado.</response>
    /// <response code="400">Algún campo no cumple el formato.</response>
    /// <response code="404">El alumno no existe.</response>
    /// <response code="409">La nueva matrícula o correo ya los usa otro alumno.</response>
    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(AlumnoDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<AlumnoDto>> Actualizar(int id, AlumnoGuardarDto datos)
    {
        var alumno = await db.Alumnos.FindAsync(id);
        if (alumno is null) return NoEncontrado();
        if (await ExisteDuplicado(datos, idExcluido: id)) return Duplicado();

        datos.CopiarA(alumno);
        await db.SaveChangesAsync();
        return alumno.ADto();
    }

    /// <summary>Elimina un alumno y, por la FK en cascada, sus calificaciones.</summary>
    /// <param name="id">Id interno del alumno.</param>
    /// <response code="204">Alumno eliminado.</response>
    /// <response code="404">El alumno no existe.</response>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Eliminar(int id)
    {
        var alumno = await db.Alumnos.FindAsync(id);
        if (alumno is null) return NoEncontrado();

        db.Alumnos.Remove(alumno);
        await db.SaveChangesAsync();
        return NoContent();
    }

    /// <summary>Devuelve las calificaciones de un alumno con los datos de cada materia.</summary>
    /// <param name="id">Id interno del alumno.</param>
    /// <response code="200">Calificaciones del alumno. Lista vacía si no tiene.</response>
    /// <response code="404">El alumno no existe.</response>
    [HttpGet("{id:int}/calificaciones")]
    [ProducesResponseType(typeof(List<CalificacionDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<List<CalificacionDto>>> ListarCalificaciones(int id)
    {
        if (!await db.Alumnos.AnyAsync(a => a.Id == id)) return NoEncontrado();

        var calificaciones = await db.Calificaciones.AsNoTracking()
            .Include(c => c.Materia)
            .Where(c => c.AlumnoId == id)
            .OrderBy(c => c.Periodo)
            .ToListAsync();
        return calificaciones.Select(c => c.ADto()).ToList();
    }

    private Task<bool> ExisteDuplicado(AlumnoGuardarDto datos, int? idExcluido) =>
        db.Alumnos.AnyAsync(a =>
            (idExcluido == null || a.Id != idExcluido) &&
            (a.NMcontrol == datos.NMcontrol || a.Correo == datos.Correo));

    private NotFoundObjectResult NoEncontrado() => NotFound(new ProblemDetails
    {
        Status = StatusCodes.Status404NotFound,
        Title = "No encontrado",
        Detail = "Alumno no encontrado.",
    });

    private ConflictObjectResult Duplicado() => Conflict(new ProblemDetails
    {
        Status = StatusCodes.Status409Conflict,
        Title = "Conflicto",
        Detail = "La matrícula o el correo ya están registrados.",
    });
}