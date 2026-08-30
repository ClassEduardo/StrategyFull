using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Strategy.Domain.Entities;

namespace Strategy.Infrastructure.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Aluno> Aluno { get; set; }
    public DbSet<Professor> Professor { get; set; }
    public DbSet<Disciplina> Disciplina { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Professor>(entity =>
        {
            entity.ToTable("professor");
            entity.Property(e => e.Id).HasDefaultValueSql("uuid()");
        });

        modelBuilder.Entity<Disciplina>(entity =>
        {
            entity.ToTable("disciplina"); 

            entity.HasOne(e => e.Professor)
                .WithMany()
                .HasForeignKey(e => e.ProfessorId);
        });

        modelBuilder.Entity<Aluno>(entity =>
        {
            entity.ToTable("aluno");
            entity.Property(e => e.Id).HasDefaultValueSql("uuid()");
        });
    }
}