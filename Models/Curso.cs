using System.ComponentModel.DataAnnotations;

namespace PortalAcademico.Data;

public class Curso
{
    public int Id { get; set; }

    [Required]
    public string Codigo { get; set; }

    [Required]
    public string Nombre { get; set; }

    public int Creditos { get; set; }

    public int CupoMaximo { get; set; }

    public DateTime HorarioInicio { get; set; }

    public DateTime HorarioFin { get; set; }

    public bool Activo { get; set; }
}