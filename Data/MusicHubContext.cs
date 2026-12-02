using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using music_hub.Models;

namespace music_hub.Data;

public partial class MusicHubContext : DbContext
{
    public MusicHubContext(DbContextOptions<MusicHubContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Admin> Admin { get; set; }

    public virtual DbSet<Album> Album { get; set; }

    public virtual DbSet<Artista> Artista { get; set; }

    public virtual DbSet<Musica> Musica { get; set; }

    public virtual DbSet<Ouvinte> Ouvinte { get; set; }

    public virtual DbSet<Playlist> Playlist { get; set; }

    public virtual DbSet<Seguidor> Seguidor { get; set; }

    public virtual DbSet<Usuario> Usuario { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Admin>(entity =>
        {
            entity.HasKey(e => e.IdAdmin).HasName("PK__ADMIN__4C3F97F4AC78D49A");

            entity.ToTable("ADMIN");

            entity.HasIndex(e => e.Nif, "UX_Admin_NIF")
                .IsUnique()
                .HasFilter("([NIF] IS NOT NULL)");

            entity.Property(e => e.IdAdmin).ValueGeneratedNever();
            entity.Property(e => e.Nif)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("NIF");

            entity.HasOne(d => d.IdAdminNavigation).WithOne(p => p.Admin)
                .HasForeignKey<Admin>(d => d.IdAdmin)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Admin_Usuario");
        });

        modelBuilder.Entity<Album>(entity =>
        {
            entity.HasKey(e => e.IdAlbum).HasName("PK__ALBUM__BF9C2A2291B9DC5A");

            entity.ToTable("ALBUM");

            entity.Property(e => e.CaminhoFoto).HasMaxLength(255);
            entity.Property(e => e.NomeAlbum).HasMaxLength(100);

            entity.HasOne(d => d.IdArtistaNavigation).WithMany(p => p.Album)
                .HasForeignKey(d => d.IdArtista)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Album_Artista");
        });

        modelBuilder.Entity<Artista>(entity =>
        {
            entity.HasKey(e => e.IdArtista).HasName("PK__ARTISTA__0A2C1925C1E90D9D");

            entity.ToTable("ARTISTA");

            entity.Property(e => e.Nome).HasMaxLength(100);
        });

        modelBuilder.Entity<Musica>(entity =>
        {
            entity.HasKey(e => e.IdMusica).HasName("PK__MUSICA__F026ACA708B55526");

            entity.ToTable("MUSICA");

            entity.Property(e => e.CaminhoFoto).HasMaxLength(255);
            entity.Property(e => e.NomeMusica).HasMaxLength(100);

            entity.HasOne(d => d.IdAlbumNavigation).WithMany(p => p.Musica)
                .HasForeignKey(d => d.IdAlbum)
                .HasConstraintName("FK_Musica_Album");

            entity.HasOne(d => d.IdArtistaNavigation).WithMany(p => p.Musica)
                .HasForeignKey(d => d.IdArtista)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Musica_Artista");

            entity.HasMany(d => d.IdPlaylist).WithMany(p => p.IdMusica)
                .UsingEntity<Dictionary<string, object>>(
                    "MusicaPlaylist",
                    r => r.HasOne<Playlist>().WithMany()
                        .HasForeignKey("IdPlaylist")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK_MusicaPlaylist_Playlist"),
                    l => l.HasOne<Musica>().WithMany()
                        .HasForeignKey("IdMusica")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK_MusicaPlaylist_Musica"),
                    j =>
                    {
                        j.HasKey("IdMusica", "IdPlaylist").HasName("PK__MUSICA_P__570C63845FF44E56");
                        j.ToTable("MUSICA_PLAYLIST");
                    });
        });

        modelBuilder.Entity<Ouvinte>(entity =>
        {
            entity.HasKey(e => e.IdOuvinte).HasName("PK__OUVINTE__FD677C5E30BF7474");

            entity.ToTable("OUVINTE");

            entity.HasIndex(e => e.Telefone, "UX_Ouvinte_Telefone")
                .IsUnique()
                .HasFilter("([Telefone] IS NOT NULL)");

            entity.Property(e => e.IdOuvinte).ValueGeneratedNever();
            entity.Property(e => e.CodVerifEmail)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.Telefone)
                .HasMaxLength(25)
                .IsUnicode(false);

            entity.HasOne(d => d.IdOuvinteNavigation).WithOne(p => p.Ouvinte)
                .HasForeignKey<Ouvinte>(d => d.IdOuvinte)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Ouvinte_Usuario");

            entity.HasMany(d => d.IdAlbum).WithMany(p => p.IdOuvinte)
                .UsingEntity<Dictionary<string, object>>(
                    "FavoritoAlbum",
                    r => r.HasOne<Album>().WithMany()
                        .HasForeignKey("IdAlbum")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK_FavoritoAlbum_Album"),
                    l => l.HasOne<Ouvinte>().WithMany()
                        .HasForeignKey("IdOuvinte")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK_FavoritoAlbum_Ouvinte"),
                    j =>
                    {
                        j.HasKey("IdOuvinte", "IdAlbum").HasName("PK__FAVORITO__C69EBEFCFC95803B");
                        j.ToTable("FAVORITO_ALBUM");
                    });

            entity.HasMany(d => d.IdMusica).WithMany(p => p.IdOuvinte)
                .UsingEntity<Dictionary<string, object>>(
                    "FavoritoMusica",
                    r => r.HasOne<Musica>().WithMany()
                        .HasForeignKey("IdMusica")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK_FavoritoMusica_Musica"),
                    l => l.HasOne<Ouvinte>().WithMany()
                        .HasForeignKey("IdOuvinte")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK_FavoritoMusica_Ouvinte"),
                    j =>
                    {
                        j.HasKey("IdOuvinte", "IdMusica").HasName("PK__FAVORITO__92651694A00A92E3");
                        j.ToTable("FAVORITO_MUSICA");
                    });
        });

        modelBuilder.Entity<Playlist>(entity =>
        {
            entity.HasKey(e => e.IdPlaylist).HasName("PK__PLAYLIST__72ACF23BDA267930");

            entity.ToTable("PLAYLIST");

            entity.Property(e => e.Descricao).HasMaxLength(255);
            entity.Property(e => e.NomePlaylist)
                .HasMaxLength(100)
                .HasDefaultValue("Playlist", "DF_Playlist_Nome");

            entity.HasOne(d => d.IdOuvinteNavigation).WithMany(p => p.Playlist)
                .HasForeignKey(d => d.IdOuvinte)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Playlist_Ouvinte");
        });

        modelBuilder.Entity<Seguidor>(entity =>
        {
            entity.HasKey(e => new { e.IdOuvinte, e.IdArtista }).HasName("PK__SEGUIDOR__BDC5BDCC968BFE63");

            entity.ToTable("SEGUIDOR");

            entity.HasOne(d => d.IdArtistaNavigation).WithMany(p => p.Seguidor)
                .HasForeignKey(d => d.IdArtista)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Seguidor_Artista");

            entity.HasOne(d => d.IdOuvinteNavigation).WithMany(p => p.Seguidor)
                .HasForeignKey(d => d.IdOuvinte)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Seguidor_Ouvinte");
        });

        modelBuilder.Entity<Usuario>(entity =>
        {
            entity.HasKey(e => e.IdUsuario).HasName("PK__USUARIO__5B65BF9715E2E5EA");

            entity.ToTable("USUARIO");

            entity.HasIndex(e => e.Email, "UQ_Usuario_Email").IsUnique();

            entity.Property(e => e.CaminhoFoto).HasMaxLength(255);
            entity.Property(e => e.Email).HasMaxLength(150);
            entity.Property(e => e.Genero).HasMaxLength(100);
            entity.Property(e => e.Nome).HasMaxLength(100);
            entity.Property(e => e.SenhaHash)
                .HasMaxLength(255)
                .IsUnicode(false);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
