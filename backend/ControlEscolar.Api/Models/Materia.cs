namespace ControlEscolar.Api.Models;

public class Materia
{
    public int Id { get; set; }
    public string Clave { get; set; } = "";
    public string Nombre { get; set; } = "";
    public string Creditos { get; set; } = "";

    public List<Calificacion> Calificaciones { get; set; } = [];
}