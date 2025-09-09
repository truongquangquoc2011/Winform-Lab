using System;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity;
using System.Linq;

namespace lab06_DAL
{
    public partial class QLCV : DbContext
    {
        public QLCV()
            : base("name=QLCV")
        {
        }

        public virtual DbSet<BenhNhan> BenhNhan { get; set; }
        public virtual DbSet<TinhTrang> TinhTrang { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            modelBuilder.Entity<TinhTrang>()
                .HasMany(e => e.BenhNhan)
                .WithRequired(e => e.TinhTrang)
                .WillCascadeOnDelete(false);
        }
    }
}
