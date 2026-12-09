using System.ComponentModel.DataAnnotations;

namespace ControlEscolar.Api.Dtos;

public record MateriaDto(int Id, string Clave, string Nombre, int Creditos, int Semestre);

public record CalificacionDto(int Id, string Periodo, int valor, MateriaDto Materia);

public class CalificacionGuardarDto
{
    [Range(1, int.MaxValue)]
    public int AlumnoId { get; set; }

    [Range(1, int.MaxValue)]
    public int MateriaId { get; set; }

    [Required, RegularExpression(@"^\d{4}-[12]\d$", ErrorMessage = "El periodo debe llevar el formato 2026-1 o 2026-2.")]
    public string Periodo { get; set; } = "";

    [Range(0, 100)]
    public int Valor { get; set; }

}