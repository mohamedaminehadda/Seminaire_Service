using Microsoft.EntityFrameworkCore;
using SeminaireService.Model;

namespace SeminaireService.DbContexts
{
    public class SeminaireContext : DbContext
    {
        public DbSet<Seminaire> Seminaires { get; set; }
        public DbSet<Specialite> Specialites { get; set; }
        public DbSet<Inscription> Inscriptions { get; set; }
        public DbSet<Participant> Participants { get; set; }
        public DbSet<Universitaire> Universitaires { get; set; }
        public DbSet<Industriel> Industriels { get; set; }

        public SeminaireContext(DbContextOptions<SeminaireContext> options)
            : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // ---- Fluent API : Seminaire ----
            modelBuilder.Entity<Seminaire>(entity =>
            {
                entity.HasKey(s => s.Code);

                entity.Property(s => s.Intitule)
                      .IsRequired()
                      .HasMaxLength(200);

                entity.Property(s => s.Lieu)
                      .IsRequired()
                      .HasMaxLength(150);

                entity.Property(s => s.Tarif)
                      .HasColumnType("decimal(10,2)")
                      .IsRequired();

                entity.Property(s => s.DateSeminaire)
                      .IsRequired();

                entity.Property(s => s.NombreMaximal)
                      .IsRequired();

                // Relation Seminaire -> Specialite (Many-to-One)
                entity.HasOne(s => s.Specialite)
                      .WithMany(sp => sp.Seminaires)
                      .HasForeignKey(s => s.SpecialiteId)
                      .OnDelete(DeleteBehavior.SetNull);
            });

            // ---- Fluent API : Specialite ----
            modelBuilder.Entity<Specialite>(entity =>
            {
                entity.HasKey(sp => sp.SpecialiteId);

                entity.Property(sp => sp.Nom)
                      .IsRequired()
                      .HasMaxLength(100);

                entity.Property(sp => sp.Abreviation)
                      .IsRequired()
                      .HasMaxLength(20);
            });

            // ---- Fluent API : Inscription ----
            modelBuilder.Entity<Inscription>(entity =>
            {
                entity.HasKey(i => i.ParticipantId);

                entity.Property(i => i.DateInscription)
                      .IsRequired()
                      .HasDefaultValueSql("GETDATE()");

                entity.Property(i => i.TauxReduction)
                      .HasColumnType("decimal(5,2)")
                      .HasDefaultValue(0);

                entity.Property(i => i.SeminaireCode)
                      .IsRequired();


                // Un participant ne peut s'inscrire qu'une fois par séminaire
                entity.HasIndex(i => new { i.SeminaireCode, i.ParticipantId })
                      .IsUnique();
            });

            // ---- Fluent API : Participant + Universitaire + Industriel (TPH) ----
            // Une seule table "Participants" avec colonne discriminateur "Type"
            modelBuilder.Entity<Participant>(entity =>
            {
                entity.HasKey(p => p.Id);

                entity.Property(p => p.Nom)
                      .IsRequired()
                      .HasMaxLength(100);

                entity.Property(p => p.Prenom)
                      .IsRequired()
                      .HasMaxLength(100);

                entity.Property(p => p.Email)
                      .IsRequired()
                      .HasMaxLength(150);

                entity.HasIndex(p => p.Email)
                      .IsUnique();

                entity.Property(p => p.NumeroTelephone)
                      .HasMaxLength(20);

                // TPH : colonne "Type" différencie Universitaire et Industriel
                entity.HasDiscriminator<string>("Type")
                      .HasValue<Participant>("Participant")
                      .HasValue<Universitaire>("Universitaire")
                      .HasValue<Industriel>("Industriel");
            });

            // Champs spécifiques Universitaire (pas de HasKey ici !)
            modelBuilder.Entity<Universitaire>(entity =>
            {
                entity.Property(u => u.Niveau)
                      .HasMaxLength(50);

                entity.Property(u => u.NomInstitut)
                      .HasMaxLength(150);
            });

            // Champs spécifiques Industriel (pas de HasKey ici !)
            modelBuilder.Entity<Industriel>(entity =>
            {
                entity.Property(i => i.Fonction)
                      .HasMaxLength(100);

                entity.Property(i => i.NomEntreprise)
                      .HasMaxLength(150);
            });
        }
    }
}
