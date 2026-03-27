using Microsoft.EntityFrameworkCore;
using QLKTX.Models;

namespace QLKTX.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
    {
    }

    public DbSet<Phong> Phong { get; set; }
    public DbSet<NguoiO> NguoiO { get; set; }
    public DbSet<VatTu> VatTu { get; set; }
    public DbSet<SuaChua> SuaChua { get; set; }
    public DbSet<NguoiRaVao> NguoiRaVao { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Cấu hình precision cho decimal
        modelBuilder.Entity<Phong>()
            .Property(p => p.GiaThang)
            .HasPrecision(18, 2);

        modelBuilder.Entity<VatTu>()
            .Property(v => v.GiaTien)
            .HasPrecision(18, 2);

        modelBuilder.Entity<SuaChua>()
            .Property(s => s.ChiPhi)
            .HasPrecision(18, 2);

        // Cấu hình quan hệ Phong - NguoiO
        modelBuilder.Entity<NguoiO>()
            .HasOne(n => n.Phong)
            .WithMany(p => p.NguoiO)
            .HasForeignKey(n => n.PhongId)
            .OnDelete(DeleteBehavior.Cascade);

        // Cấu hình quan hệ Phong - SuaChua
        modelBuilder.Entity<SuaChua>()
            .HasOne(s => s.Phong)
            .WithMany(p => p.SuaChua)
            .HasForeignKey(s => s.PhongId)
            .OnDelete(DeleteBehavior.Cascade);

        // Cấu hình quan hệ Phong - NguoiRaVao
        modelBuilder.Entity<NguoiRaVao>()
            .HasOne(n => n.Phong)
            .WithMany(p => p.NguoiRaVao)
            .HasForeignKey(n => n.PhongId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
