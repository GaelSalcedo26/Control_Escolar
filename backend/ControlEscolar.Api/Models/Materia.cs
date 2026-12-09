namespace ControlEscolar.Api.Models;

public class Materia
{
    public int Id { get; set; }
    public string Clave { get; set; } = "";
    public string Nombre { get; set; } = "";
    public int Creditos { get; set; }
    public int Semestre { get; set; }

    public List<Calificacion> Calificaciones { get; set; } = [];
}