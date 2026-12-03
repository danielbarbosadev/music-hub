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

    public virtual DbSet<MusicaPlaylist> MusicaPlaylist { get; set; }

    public virtual DbSet<Ouvinte> Ouvinte { get; set; }

    public virtual DbSet<Playlist> Playlist { get; set; }

    public virtual DbSet<Seguidor> Seguidor { get; set; }

    public virtual DbSet<Usuario> Usuario { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Admin>(entity =>
        {
            entity.HasKey(e => e.IdAdmin).HasName("PK__ADMIN__4C3F97F4D207B337");

            entity.ToTable("ADMIN");

            entity.HasIndex(e => e.Nif, "UX_Admin_NIF")
                .IsUnique()
                .HasFilter("([NIF] IS NOT NULL)");

            entity.Property(e => e.IdAdmin).ValueGeneratedNever();
            entity.Property(e => e.Nif)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("NIF");
            entity.Property(e => e.TipoPerfil).HasDefaultValue((byte)2, "DF_Admin_TipoPerfil");

            entity.HasOne(d => d.Usuario).WithMany(p => p.Admin)
                .HasPrincipalKey(p => new { p.IdUsuario, p.TipoPerfil })
                .HasForeignKey(d => new { d.IdAdmin, d.TipoPerfil })
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Admin_Usuario");
        });

        modelBuilder.Entity<Album>(entity =>
        {
            entity.HasKey(e => e.IdAlbum).HasName("PK__ALBUM__BF9C2A226024E63A");

            entity.ToTable("ALBUM");

            entity.HasIndex(e => new { e.IdAlbum, e.IdArtista }, "UQ_Album_IdAlbum_IdArtista").IsUnique();

            entity.Property(e => e.CaminhoFoto).HasMaxLength(255);
            entity.Property(e => e.NomeAlbum).HasMaxLength(100);

            entity.HasOne(d => d.IdArtistaNavigation).WithMany(p => p.Album)
                .HasForeignKey(d => d.IdArtista)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Album_Artista");
        });

        modelBuilder.Entity<Artista>(entity =>
        {
            entity.HasKey(e => e.IdArtista).HasName("PK__ARTISTA__0A2C1925DC7B55E0");

            entity.ToTable("ARTISTA");

            entity.Property(e => e.Nome).HasMaxLength(100);
        });

        modelBuilder.Entity<Musica>(entity =>
        {
            entity.HasKey(e => e.IdMusica).HasName("PK__MUSICA__F026ACA7A2B3AAE7");

            entity.ToTable("MUSICA");

            entity.Property(e => e.CaminhoAudio).HasMaxLength(2048);
            entity.Property(e => e.CaminhoFoto).HasMaxLength(255);
            entity.Property(e => e.NomeMusica).HasMaxLength(100);

            entity.HasOne(d => d.IdArtistaNavigation).WithMany(p => p.Musica)
                .HasForeignKey(d => d.IdArtista)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Musica_Artista");

            entity.HasOne(d => d.Album).WithMany(p => p.Musica)
                .HasPrincipalKey(p => new { p.IdAlbum, p.IdArtista })
                .HasForeignKey(d => new { d.IdAlbum, d.IdArtista })
                .HasConstraintName("FK_Musica_Album");
        });

        modelBuilder.Entity<MusicaPlaylist>(entity =>
        {
            entity.HasKey(e => new { e.IdMusica, e.IdPlaylist }).HasName("PK__MUSICA_P__570C63843EB31C2D");

            entity.ToTable("MUSICA_PLAYLIST");

            entity.HasIndex(e => new { e.IdPlaylist, e.Posicao }, "UQ_MusicaPlaylist_Posicao").IsUnique();

            entity.HasOne(d => d.IdMusicaNavigation).WithMany(p => p.MusicaPlaylist)
                .HasForeignKey(d => d.IdMusica)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_MusicaPlaylist_Musica");

            entity.HasOne(d => d.IdPlaylistNavigation).WithMany(p => p.MusicaPlaylist)
                .HasForeignKey(d => d.IdPlaylist)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_MusicaPlaylist_Playlist");
        });

        modelBuilder.Entity<Ouvinte>(entity =>
        {
            entity.HasKey(e => e.IdOuvinte).HasName("PK__OUVINTE__FD677C5EEAFCAA83");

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
            entity.Property(e => e.TipoPerfil).HasDefaultValue((byte)1, "DF_Ouvinte_TipoPerfil");

            entity.HasOne(d => d.Usuario).WithMany(p => p.Ouvinte)
                .HasPrincipalKey(p => new { p.IdUsuario, p.TipoPerfil })
                .HasForeignKey(d => new { d.IdOuvinte, d.TipoPerfil })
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
                        j.HasKey("IdOuvinte", "IdAlbum").HasName("PK__FAVORITO__C69EBEFC954AD205");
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
                        j.HasKey("IdOuvinte", "IdMusica").HasName("PK__FAVORITO__926516945909738D");
                        j.ToTable("FAVORITO_MUSICA");
                    });
        });

        modelBuilder.Entity<Playlist>(entity =>
        {
            entity.HasKey(e => e.IdPlaylist).HasName("PK__PLAYLIST__72ACF23BE45D33BD");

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
            entity.HasKey(e => new { e.IdOuvinte, e.IdArtista }).HasName("PK__SEGUIDOR__BDC5BDCC353231D1");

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
            entity.HasKey(e => e.IdUsuario).HasName("PK__USUARIO__5B65BF9785057EB5");

            entity.ToTable("USUARIO");

            entity.HasIndex(e => e.Email, "UQ_Usuario_Email").IsUnique();

            entity.HasIndex(e => new { e.IdUsuario, e.TipoPerfil }, "UQ_Usuario_IdUsuario_TipoPerfil").IsUnique();

            entity.Property(e => e.CaminhoFoto).HasMaxLength(255);
            entity.Property(e => e.Email).HasMaxLength(150);
            entity.Property(e => e.Genero).HasMaxLength(100);
            entity.Property(e => e.Nome).HasMaxLength(100);
            entity.Property(e => e.SenhaHash)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.TipoPerfil).HasDefaultValue((byte)1, "DF_Usuario_TipoPerfil");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
