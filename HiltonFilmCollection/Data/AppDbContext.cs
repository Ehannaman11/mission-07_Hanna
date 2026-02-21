using Microsoft.EntityFrameworkCore;
using HiltonFilmCollection.Models;

namespace HiltonFilmCollection.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Movie> Movies { get; set; }
    public DbSet<Category> Categories { get; set; }
}
