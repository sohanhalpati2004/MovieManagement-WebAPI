using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace MovieManagement_Api.Models;

public partial class MovieDBContext : DbContext
{
    public MovieDBContext()
    {
    }

    public MovieDBContext(DbContextOptions<MovieDBContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Movie> Movies { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Movie>(entity =>
        {
            entity.Property(e => e.CreatedDate).HasDefaultValueSql("(getutcdate())");
            entity.Property(e => e.UpdatedDate).HasDefaultValueSql("(getutcdate())");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
