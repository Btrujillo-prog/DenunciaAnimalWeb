using DenunciaAnimalWeb.Models;
using Microsoft.EntityFrameworkCore;

namespace DenunciaAnimalWeb.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<ReporteAnimal> ReportesAnimales => Set<ReporteAnimal>();
    public DbSet<FotoEvidencia> FotosEvidencia => Set<FotoEvidencia>();
}
