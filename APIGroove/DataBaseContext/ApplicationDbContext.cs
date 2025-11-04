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
        public DbSet<Trainer> Trainers { get; set; }
        public DbSet<Abonement> Abonements { get; set; }
        public DbSet<Purchase> Purchases { get; set; }
        public DbSet<Sostav> Sostavs { get; set; }
        public DbSet<ActiveAbonement> ActiveAbonements { get; set; }
        public DbSet<GroupClass> GroupClasses { get; set; }
        public DbSet<PersClass> PersClasses { get; set; }
        public DbSet<RegistryList> RegistryLists { get; set; }
        public DbSet<ArendaHall> ArendaHalls { get; set; }



        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options) { }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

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

            modelBuilder.Entity<GroupClass>()
                .HasOne(gc => gc.Type)
                .WithMany(t => t.GroupClasses)
                .HasForeignKey(gc => gc.Id_type);

            modelBuilder.Entity<GroupClass>()
                .HasOne(gc => gc.Trainer)
                .WithMany(t => t.GroupClasses)
                .HasForeignKey(gc => gc.Id_trainer);

            modelBuilder.Entity<GroupClass>()
                .HasOne(gc => gc.Hall)
                .WithMany(h => h.GroupClasses)
                .HasForeignKey(gc => gc.Id_hall);

            modelBuilder.Entity<PersClass>()
                .HasOne(pc => pc.User)
                .WithMany(u => u.PersClasses)
                .HasForeignKey(pc => pc.Id_user);

            modelBuilder.Entity<PersClass>()
                .HasOne(pc => pc.Trainer)
                .WithMany(t => t.PersClasses)
                .HasForeignKey(pc => pc.Id_trainer);

            modelBuilder.Entity<PersClass>()
                .HasOne(pc => pc.Type)
                .WithMany(t => t.PersClasses)
                .HasForeignKey(pc => pc.Id_type);

            modelBuilder.Entity<PersClass>()
                .HasOne(pc => pc.Hall)
                .WithMany(h => h.PersClasses)
                .HasForeignKey(pc => pc.Id_hall);

            modelBuilder.Entity<RegistryList>()
                .HasOne(rl => rl.User)
                .WithMany(u => u.RegistryLists)
                .HasForeignKey(rl => rl.Id_user)
                .OnDelete(DeleteBehavior.Restrict); // или .NoAction()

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
        }
    }
}
