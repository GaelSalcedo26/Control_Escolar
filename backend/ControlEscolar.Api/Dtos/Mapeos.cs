using ControlEscolar.Api.Models;

namespace ControlEscolar.Api.Dtos;

public static class Mapeos
{
    public static AlumnoDto ADto(this Alumno a) =>
        new(a.Id, a.NMcontrol, a.Nombre, a.Apellido, a.Correo, a.Carrera, a.FechaNacimiento, a.Semestre);
    
    public static MateriaDto ADto(this Materia m) =>
        new(m.Id, m.Clave, m.Nombre, m.Creditos, m.Semestre);

    public static CalificacionDto ADto(this Calificacion c) =>
        new(c.Id, c.Periodo, c.Valor, c.Materia!.ADto());

    public static void CopiarA(this AlumnoGuardarDto dto, Alumno alumno)
    {
        alumno.NMcontrol = dto.NMcontrol;
        alumno.Nombre = dto.Nombre;
        alumno.Apellido = dto.Apellido;
        alumno.Correo = dto.Correo;
        alumno.Carrera = dto.Carrera;
        alumno.FechaNacimiento = dto.FechaNacimiento ?? default;
        alumno.Semestre = dto.Semestre;
    }
    
}