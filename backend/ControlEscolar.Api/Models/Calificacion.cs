namespace ControlEscolar.Api.Models
{
    public class Calificacion
    {
        public int Id { get; set; }
        public int NMcontrol { get; set; }
        public int MateriaId { get; set; }
        public string Periodo { get; set; } = "";
        public int Valor { get; set; }

        public Alumno? Alumno { get; set; }
        public Materia? Materia { get; set; }
    }
}