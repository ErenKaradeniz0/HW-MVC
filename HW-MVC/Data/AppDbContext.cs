using HW_MVC.Models;
using Microsoft.EntityFrameworkCore;

namespace HW_MVC.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Cari> Cariler => Set<Cari>();
    public DbSet<Stok> Stoklar => Set<Stok>();
}
