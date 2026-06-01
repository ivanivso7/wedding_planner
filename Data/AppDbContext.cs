using Microsoft.EntityFrameworkCore;
using Vjezbe2.Models;

namespace Vjezbe2.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(
      DbContextOptions<AppDbContext> opt)
      : base(opt) { }

    public DbSet<PartnerCategory> PartnerCategories => Set<PartnerCategory>();

    public DbSet<Partner> Partners => Set<Partner>();

    public DbSet<Restaurant> Restaurants => Set<Restaurant>();
}
