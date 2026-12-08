namespace ControlEscolar.Api.Models;

public class Alumno
{
    public int Id { get; set; }
    public string NMcontrol { get; set; } = "";
    public string Nombre { get; set; } = "";
    public string Apellido { get; set; } = "";
    public string Correo { get; set; } = "";
    public string Carrera { get; set; } = "";
    public DateOnly FechaNacimiento { get; set; }
    public int Semestre { get; set; }

    public List<Calificacion> Calificaciones { get; set; } = [];
}