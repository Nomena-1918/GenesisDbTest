namespace GenesisDb.Data;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using Models;

public class GenesisDbContext : DbContext
{
  public DbSet<Adresse> Adresses { get; set; }
  public DbSet<Categorie> Categories { get; set; }
  public DbSet<Participer> Participers { get; set; }
  public DbSet<Passeport> Passeports { get; set; }
  public DbSet<Personne> Personnes { get; set; }
  public DbSet<Projet> Projets { get; set; }
  public DbSet<VueParticipationProjet> VueParticipationProjets { get; set; }
  public DbSet<VuePersonnesAdresse> VuePersonnesAdresses { get; set; }
  public DbSet<VuePersonnesPasseport> VuePersonnesPasseports { get; set; }
  
  public GenesisDbContext(DbContextOptions<GenesisDbContext> options) : base(options)
  {
  }

  protected override void OnModelCreating(ModelBuilder modelBuilder)
  {
    base.OnModelCreating(modelBuilder);
    modelBuilder.Entity<VueParticipationProjet>(entity =>
    {
      entity.HasNoKey();
      entity.ToView("vue_participation_projets"); 
    });
    modelBuilder.Entity<VuePersonnesAdresse>(entity =>
    {
      entity.HasNoKey();
      entity.ToView("vue_personnes_adresses"); 
    });
    modelBuilder.Entity<VuePersonnesPasseport>(entity =>
    {
      entity.HasNoKey();
      entity.ToView("vue_personnes_passeports"); 
    });
    
  }
}
