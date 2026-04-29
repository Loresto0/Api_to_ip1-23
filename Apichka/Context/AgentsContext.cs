using System;
using System.Collections.Generic;
using Apichka.Models;
using Microsoft.EntityFrameworkCore;

namespace Apichka.Context;

public partial class AgentsContext : DbContext
{
    public AgentsContext()
    {
    }

    public AgentsContext(DbContextOptions<AgentsContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Client> Clients { get; set; }

    public virtual DbSet<Gender> Genders { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseNpgsql("Host=localhost; Database=Agents; Username=postgres; Password=ddddd");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Client>(entity =>
        {
            entity.HasKey(e => e.Idclient).HasName("clients_pk");

            entity.ToTable("clients");

            entity.Property(e => e.Idclient)
                .ValueGeneratedNever()
                .HasColumnName("idclient");
            entity.Property(e => e.Firstname).HasColumnName("firstname");
            entity.Property(e => e.IdGender).HasColumnName("id_gender");
            entity.Property(e => e.Lastname).HasColumnName("lastname");
            entity.Property(e => e.Patronomyc).HasColumnName("patronomyc");

            entity.HasOne(d => d.IdGenderNavigation).WithMany(p => p.Clients)
                .HasForeignKey(d => d.IdGender)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("clients_gender_fk");
        });

        modelBuilder.Entity<Gender>(entity =>
        {
            entity.HasKey(e => e.IdGender).HasName("gender_pk");

            entity.ToTable("gender");

            entity.Property(e => e.IdGender).HasColumnName("id_gender");
            entity.Property(e => e.Namegender).HasColumnName("namegender");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
