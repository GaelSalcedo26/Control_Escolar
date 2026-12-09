using System.ComponentModel.DataAnnotations;

namespace ControlEscolar.Api.Dtos;

/// <summary>Alumno tal como lo devuelve la API.</summary>
public record AlumnoDto(
    int Id, string NMcontrol, string Nombre, string Apellido, string Correo,
    string Carrera, DateOnly FechaNacimiento, int Semestre);

/// <summary>Datos para registrar o actualizar un alumno.</summary>
public class AlumnoGuardarDto
{
    /// <summary>Número de control de 8 dígitos.</summary>
    /// <example>21490123</example>
    [Required, RegularExpression(@"^\d{8}$", ErrorMessage = "El número de control debe tener 8 dígitos.")]
    public string NMcontrol { get; set; } = "";

    /// <example>Ana</example>
    [Required, StringLength(60, MinimumLength = 2)]
    public string Nombre { get; set; } = "";

    /// <example>López Ramírez</example>
    [Required, StringLength(60, MinimumLength = 2)]
    public string Apellido { get; set; } = "";

    /// <example>ana.lopez@ocotlan.tecnm.mx</example>
    [Required, EmailAddress, StringLength(60)]
    public string Correo { get; set; } = "";

    /// <example>Ing. en Sistemas Computacionales</example>
    [Required, StringLength(60, MinimumLength = 2)]
    public string Carrera { get; set; } = "";

    /// <summary>Fecha de nacimiento (AAAA-MM-DD).</summary>
    /// <example>2004-05-17</example>
    [Required]
    public DateOnly? FechaNacimiento { get; set; }

    /// <summary>Semestre actual, de 1 a 12.</summary>
    /// <example>7</example>
    [Range(1, 12)]
    public int Semestre { get; set; }
}