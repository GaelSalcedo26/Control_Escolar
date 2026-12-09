using ControlEscolar.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace ControlEscolar.Api.Data;


public class ControlEscolarContext(DbContextOptions<ControlEscolarContext> options) : DbContext(options)
{ 
    public DbSet<Alumno> Alumnos => Set<Alumno>();
    public DbSet<Materia> Materias => Set<Materia>();
    public DbSet<Calificacion> Calificaciones => Set<Calificacion>();
}