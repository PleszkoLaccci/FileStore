using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace FileStore.Models;

public partial class FileStoreContext : DbContext
{
    public FileStoreContext(DbContextOptions<FileStoreContext> options)
        : base(options)
    {
    }

    public virtual DbSet<File> Files { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder
            .UseCollation("utf8mb4_general_ci")
            .HasCharSet("utf8mb4");

        modelBuilder.Entity<File>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("files");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.ContentType).HasColumnType("text");
            entity.Property(e => e.FileName).HasColumnType("text");
            entity.Property(e => e.Regtime).HasColumnType("datetime");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
