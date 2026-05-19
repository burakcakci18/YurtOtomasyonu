using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using YurtOtomasyonu.EntityLayer;
using YurtOtomasyonu.EntityLayer.Enum;

namespace YurtOtomasyonu.DataAccessLayer.Context
{
    public class YurtDbContext : DbContext
    {
        public YurtDbContext(DbContextOptions<YurtDbContext> options) : base(options) { }

        public YurtDbContext()
        {
        }

        public DbSet<Kullanici> Kullanicilar { get; set; }
        public DbSet<Oda> Odalar { get; set; }
        public DbSet<OdaKayit> OdaKayitlari { get; set; }
        public DbSet<Yoklama> Yoklamalar { get; set; }


        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlServer(@"Server=(localdb)\MSSQLLocalDB;Database=YurtAppDb;Trusted_Connection=True;");
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Kullanici
            modelBuilder.Entity<Kullanici>(e =>
            {
                e.HasIndex(k => k.KullaniciAdi).IsUnique();
                e.Property(k => k.Rol).HasConversion<int>();
            });

            // Oda
            modelBuilder.Entity<Oda>(e =>
            {
                e.HasIndex(o => o.OdaNo).IsUnique();
                e.Property(o => o.OdaTipi).HasConversion<int>();
                e.Property(o => o.OdaDurumu).HasConversion<int>();
            });

            // OdaKayit - bir kullanicinin tek aktif kaydi olabilir
            modelBuilder.Entity<OdaKayit>(e =>
            {
                e.HasOne(ok => ok.Kullanici)
                    .WithOne(k => k.OdaKayit)
                    .HasForeignKey<OdaKayit>(ok => ok.KullaniciId)
                    .OnDelete(DeleteBehavior.Restrict);

                e.HasOne(ok => ok.Oda)
                    .WithMany(o => o.OdaKayitlari)
                    .HasForeignKey(ok => ok.OdaId)
                    .OnDelete(DeleteBehavior.Restrict);

                e.Property(ok => ok.KayitDurumu).HasConversion<int>();
            });

            // Yoklama - ayni gun ayni kullanicidan tek yoklama
            modelBuilder.Entity<Yoklama>(e =>
            {
                e.HasOne(y => y.Kullanici)
                    .WithMany(k => k.Yoklamalar)
                    .HasForeignKey(y => y.KullaniciId)
                    .OnDelete(DeleteBehavior.Cascade);

                e.HasIndex(y => new { y.KullaniciId, y.Tarih }).IsUnique();
                e.Property(y => y.Durum).HasConversion<int>();
            });

            // Seed: Admin kullanicisi
            modelBuilder.Entity<Kullanici>().HasData(new Kullanici
            {
                Id = 1,
                Ad = "Sistem",
                Soyad = "Admin",
                KullaniciAdi = "admin",
                Parola = "admin123",
                Rol = Rol.Admin,
                AktifMi = true,
                KayitTarihi = new DateTime(2024, 1, 1)
            });
        }
    }
}
