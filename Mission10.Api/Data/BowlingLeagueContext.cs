using Microsoft.EntityFrameworkCore;
using Mission10.Api.Models;

namespace Mission10.Api.Data;

public class BowlingLeagueContext(DbContextOptions<BowlingLeagueContext> options) : DbContext(options)
{
    public DbSet<Bowler> Bowlers => Set<Bowler>();
    public DbSet<Team> Teams => Set<Team>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Bowler>(entity =>
        {
            entity.ToTable("Bowlers");
            entity.HasKey(b => b.BowlerId);

            entity.Property(b => b.BowlerId).HasColumnName("BowlerID");
            entity.Property(b => b.BowlerLastName).HasColumnName("BowlerLastName");
            entity.Property(b => b.BowlerFirstName).HasColumnName("BowlerFirstName");
            entity.Property(b => b.BowlerMiddleInit).HasColumnName("BowlerMiddleInit");
            entity.Property(b => b.BowlerAddress).HasColumnName("BowlerAddress");
            entity.Property(b => b.BowlerCity).HasColumnName("BowlerCity");
            entity.Property(b => b.BowlerState).HasColumnName("BowlerState");
            entity.Property(b => b.BowlerZip).HasColumnName("BowlerZip");
            entity.Property(b => b.BowlerPhoneNumber).HasColumnName("BowlerPhoneNumber");
            entity.Property(b => b.TeamId).HasColumnName("TeamID");

            entity.HasOne(b => b.Team)
                .WithMany(t => t.Bowlers)
                .HasForeignKey(b => b.TeamId);
        });

        modelBuilder.Entity<Team>(entity =>
        {
            entity.ToTable("Teams");
            entity.HasKey(t => t.TeamId);

            entity.Property(t => t.TeamId).HasColumnName("TeamID");
            entity.Property(t => t.TeamName).HasColumnName("TeamName");
            entity.Property(t => t.CaptainId).HasColumnName("CaptainID");
        });
    }
}
