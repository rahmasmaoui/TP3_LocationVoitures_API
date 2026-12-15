using Microsoft.EntityFrameworkCore;
using LocationVoitures.Api.Models;

namespace LocationVoitures.Api.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(
        DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<CategoryVoiture> CategoriesVoitures { get; set; }

    public DbSet<Voiture> Voitures { get; set; }
}