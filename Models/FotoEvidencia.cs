namespace DenunciaAnimalWeb.Models;

public class FotoEvidencia
{
    public int Id { get; set; }
    public string RutaArchivo { get; set; } = string.Empty;

    // Clave foránea que conecta cada foto con su reporte
    public int ReporteAnimalId { get; set; }
    public ReporteAnimal? ReporteAnimal { get; set; }
}
