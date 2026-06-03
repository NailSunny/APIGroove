using APIGroove.Model;
using Microsoft.EntityFrameworkCore;

namespace APIGroove.DataBaseContext

{
    public class ApplicationDbContext : DbContext
    {
        public DbSet<CartItem> CartItems { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<Hall> Halls { get; set; }
        public DbSet<TypeClass> TypeClasses { get; set; }
        public DbSet<Abonement> Abonements { get; set; }
        public DbSet<Purchase> Purchases { get; set; }
        public DbSet<Sostav> Sostavs { get; set; }
        public DbSet<ActiveAbonement> ActiveAbonements { get; set; }
        public DbSet<GroupClass> GroupClasses { get; set; }
        public DbSet<PersClass> PersClasses { get; set; }
        public DbSet<RegistryList> RegistryLists { get; set; }
        public DbSet<ArendaHall> ArendaHalls { get; set; }
        public DbSet<TrainerTypeClass> TrainerTypeClasses { get; set; }
        public DbSet<NewsBanner> NewsBanners { get; set; }
        public DbSet<OrganizationData> OrganizationData { get; set; }



        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options) { }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<User>(entity =>
            {
                entity.Property(u => u.Role)
                    .HasMaxLength(32)
                    .IsRequired();

                entity.Property(u => u.Email).HasMaxLength(256);
                entity.Property(u => u.Phone).HasMaxLength(32);
                entity.Property(u => u.Name_user).HasMaxLength(100);
                entity.Property(u => u.Familia_user).HasMaxLength(100);
                entity.Property(u => u.Patronymic).HasMaxLength(100);
                entity.Property(u => u.Photo).HasMaxLength(512);
                entity.Property(u => u.Information).HasColumnType("nvarchar(max)");

                entity.HasIndex(u => u.Role)
                    .HasDatabaseName("IX_Users_Role");

                entity.HasIndex(u => u.Email)
                    .IsUnique()
                    .HasDatabaseName("IX_Users_Email")
                    .HasFilter("[Email] IS NOT NULL");
            });

            modelBuilder.Entity<Abonement>()
                .HasOne(a => a.Type)
                .WithMany(t => t.Abonements)
                .HasForeignKey(a => a.Id_type)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Purchase>()
                .HasOne(p => p.User)
                .WithMany(u => u.Purchases)
                .HasForeignKey(p => p.Id_user);

            modelBuilder.Entity<Sostav>()
                .HasOne(s => s.Purchase)
                .WithMany(p => p.Sostav)
                .HasForeignKey(s => s.Id_purchase);

            modelBuilder.Entity<Sostav>()
                .HasOne(s => s.Abonement)
                .WithMany(a => a.Sostav)
                .HasForeignKey(s => s.Id_abonement);

            modelBuilder.Entity<ActiveAbonement>()
                .HasOne(a => a.User)
                .WithMany(u => u.ActiveAbonements)
                .HasForeignKey(a => a.Id_user);

            modelBuilder.Entity<ActiveAbonement>()
                .HasOne(a => a.Abonement)
                .WithMany(ab => ab.ActiveAbonements)
                .HasForeignKey(a => a.Id_abonement);

            modelBuilder.Entity<ActiveAbonement>()
                .HasOne(a => a.Purchase)
                .WithMany()
                .HasForeignKey(a => a.Id_purchase)
                .IsRequired(false);

            modelBuilder.Entity<GroupClass>()
                .HasOne(gc => gc.Type)
                .WithMany(t => t.GroupClasses)
                .HasForeignKey(gc => gc.Id_type);

            modelBuilder.Entity<GroupClass>()
                .HasOne(gc => gc.TrainerUser)
                .WithMany(u => u.GroupClasses)
                .HasForeignKey(gc => gc.Id_user)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<GroupClass>()
                .HasOne(gc => gc.Hall)
                .WithMany(h => h.GroupClasses)
                .HasForeignKey(gc => gc.Id_hall);

            modelBuilder.Entity<PersClass>()
                .HasOne(pc => pc.User)
                .WithMany(u => u.PersClasses)
                .HasForeignKey(pc => pc.Id_user)
                .IsRequired(false);

            modelBuilder.Entity<TrainerTypeClass>()
                .HasOne(tt => tt.User)
                .WithMany(u => u.TrainerTypeClasses)
                .HasForeignKey(tt => tt.Id_user)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<TrainerTypeClass>()
                .HasOne(tt => tt.Type)
                .WithMany()
                .HasForeignKey(tt => tt.Id_type)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<PersClass>()
                .HasOne(pc => pc.TrainerUser)
                .WithMany(u => u.TrainerPersClasses)
                .HasForeignKey(pc => pc.Id_user_trainer)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<PersClass>()
                .HasOne(pc => pc.Type)
                .WithMany(t => t.PersClasses)
                .HasForeignKey(pc => pc.Id_type)
                .IsRequired(false);

            modelBuilder.Entity<PersClass>()
                .HasOne(pc => pc.Hall)
                .WithMany(h => h.PersClasses)
                .HasForeignKey(pc => pc.Id_hall);

            modelBuilder.Entity<RegistryList>(entity =>
            {
                entity.Property(r => r.Status)
                    .HasMaxLength(32)
                    .HasDefaultValue(RegistryListStatus.Active);
            });

            modelBuilder.Entity<RegistryList>()
                .HasOne(rl => rl.User)
                .WithMany(u => u.RegistryLists)
                .HasForeignKey(rl => rl.Id_user)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<RegistryList>()
                .HasOne(rl => rl.ActiveAbonement)
                .WithMany(aa => aa.RegistryLists)
                .HasForeignKey(rl => rl.Id_active)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<RegistryList>()
                .HasOne(rl => rl.Class)
                .WithMany()
                .HasForeignKey(rl => rl.Id_class)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<ArendaHall>()
                .HasOne(ah => ah.User)
                .WithMany(u => u.ArendaHalls)
                .HasForeignKey(ah => ah.Id_user);

            modelBuilder.Entity<ArendaHall>()
                .HasOne(ah => ah.Hall)
                .WithMany(h => h.ArendaHalls)
                .HasForeignKey(ah => ah.Id_hall);

            modelBuilder.Entity<ArendaHall>(entity =>
            {
                entity.Property(a => a.Status)
                    .HasMaxLength(32)
                    .HasDefaultValue(HallRentalStatus.Active);
                entity.Property(a => a.Duration_hours)
                    .HasDefaultValue(1);
            });

            modelBuilder.Entity<Hall>(entity =>
            {
                entity.Property(h => h.PhotoUrl).HasMaxLength(512);
                entity.Property(h => h.Parameters).HasMaxLength(100);
            });

            modelBuilder.Entity<NewsBanner>(entity =>
            {
                entity.Property(n => n.ImageUrl).HasMaxLength(512).IsRequired();
            });

            modelBuilder.Entity<OrganizationData>(entity =>
            {
                entity.Property(o => o.LogoUrl).HasMaxLength(512);
                entity.Property(o => o.Address).HasMaxLength(500);
                entity.Property(o => o.Phone).HasMaxLength(50);
                entity.Property(o => o.VkUrl).HasMaxLength(500);
            });
        }
    }
}
