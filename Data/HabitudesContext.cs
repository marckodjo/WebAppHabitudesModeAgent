using Microsoft.EntityFrameworkCore;
using WebAppHabitudesModeAgent.Models;

namespace WebAppHabitudesModeAgent.Data
{
    public class HabitudesContext : DbContext
    {
        public HabitudesContext(DbContextOptions<HabitudesContext> options) : base(options)
        {
        }

        public DbSet<Habitude> Habitudes { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Habitude>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Nom).IsRequired().HasMaxLength(200);
                entity.Property(e => e.Frequence).IsRequired().HasMaxLength(100);
                entity.Property(e => e.Notes).HasMaxLength(1000);
            });

            // Données d'exemple
            modelBuilder.Entity<Habitude>().HasData(
                new Habitude
                {
                    Id = 1,
                    Nom = "Faire du sport",
                    Frequence = "Quotidien",
                    DerniereSaisie = DateTime.Now.AddDays(-1),
                    Notes = "30 minutes d'exercice minimum"
                },
                new Habitude
                {
                    Id = 2,
                    Nom = "Méditation",
                    Frequence = "Quotidien",
                    DerniereSaisie = DateTime.Now.AddDays(-2),
                    Notes = "10 minutes de méditation le matin"
                },
                new Habitude
                {
                    Id = 3,
                    Nom = "Lecture",
                    Frequence = "Quotidien",
                    DerniereSaisie = DateTime.Now.AddDays(-1),
                    Notes = "Lire au moins 20 pages par jour"
                },
                new Habitude
                {
                    Id = 4,
                    Nom = "Boire de l'eau",
                    Frequence = "Quotidien",
                    DerniereSaisie = DateTime.Now,
                    Notes = "8 verres d'eau par jour"
                },
                new Habitude
                {
                    Id = 5,
                    Nom = "Apprendre une langue",
                    Frequence = "Hebdomadaire",
                    DerniereSaisie = DateTime.Now.AddDays(-3),
                    Notes = "Pratiquer 30 minutes de français"
                }
            );
        }
    }
}