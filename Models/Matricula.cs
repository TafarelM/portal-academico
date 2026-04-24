using System.ComponentModel.DataAnnotations;

namespace PortalAcademico.Data;

public class Matricula
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Debe seleccionar un curso")]
    public int CursoId { get; set; }

    public Curso Curso { get; set; }

    public string UsuarioId { get; set; }

    public DateTime FechaRegistro { get; set; }

    public string Estado { get; set; }
}