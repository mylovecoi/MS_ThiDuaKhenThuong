using Microsoft.EntityFrameworkCore;
using PhongTraoThiDuaService.DataAccess.Entities;

namespace PhongTraoThiDuaService.DataAccess
{
    public class PhongTraoDbContext(DbContextOptions<PhongTraoDbContext> options): DbContext(options)
    {
        public DbSet<DsPhongTraoThiDua> DsPhongTraoThiDuas { get; set; }
        public DbSet<DsPhongTraoThiDua_TaiLieu> DsPhongTraoThiDua_TaiLieus { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<DsPhongTraoThiDua_TaiLieu>()
                .HasOne<DsPhongTraoThiDua>()
                .WithMany()
                .HasForeignKey(t => t.PhongTraoId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
