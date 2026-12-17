using System.ComponentModel.DataAnnotations;

namespace DenunciaAnimalWeb.Models;

public class ReporteAnimal
{
    public int Id { get; set; }

    // Folio único para seguimiento ciudadano (ej. MA-2026-4821)
    public string Folio { get; set; } = string.Empty;

    [Required(ErrorMessage = "Selecciona el tipo de animal.")]
    public string Especie { get; set; } = string.Empty;

    [Required(ErrorMessage = "Selecciona el tipo de maltrato o situación.")]
    public string TipoMaltrato { get; set; } = string.Empty;

    [Required(ErrorMessage = "Selecciona el nivel de urgencia.")]
    public string Urgencia { get; set; } = "Media";

    [Required(ErrorMessage = "Indica el municipio.")]
    public string Municipio { get; set; } = string.Empty;

    [Required(ErrorMessage = "Indica la colonia o localidad.")]
    public string Colonia { get; set; } = string.Empty;

    [Required(ErrorMessage = "Escribe la calle, número o ubicación exacta.")]
    public string CalleYNumero { get; set; } = string.Empty;

    public string? Referencias { get; set; }

    [Required(ErrorMessage = "Describe brevemente lo que sucede con el animal.")]
    public string Descripcion { get; set; } = string.Empty;

    // Control de privacidad
    public bool EsAnonima { get; set; } = true;
    public string? NombreDenunciante { get; set; }
    public string? TelefonoDenunciante { get; set; }

    // Seguimiento de atención
    public DateTime FechaReporte { get; set; } = DateTime.Now;
    public string Estatus { get; set; } = "Pendiente de revisión";
    public string? ObservacionesInspector { get; set; }

    // Relación 1 a muchos: un reporte puede tener varias fotos
    public List<FotoEvidencia> Fotos { get; set; } = new();
}
