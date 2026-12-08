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

    public virtual DbSet<VwArtistaComSeguidores> VwArtistaComSeguidores { get; set; }

    public virtual DbSet<VwPlaylistComQuantidade> VwPlaylistComQuantidade { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Admin>(entity =>
        {
            entity.HasKey(e => e.IdAdministrador).HasName("PK__ADMIN__2B3E34A8AC02BC9D");

            entity.ToTable("ADMIN");

            entity.HasIndex(e => e.Nif, "UQ__ADMIN__C7DEC33081BFDE38").IsUnique();

            entity.Property(e => e.IdAdministrador).ValueGeneratedNever();
            entity.Property(e => e.Nif)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("NIF");
            entity.Property(e => e.TipoUsuario)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValue("Admin");

            entity.HasOne(d => d.Usuario).WithMany(p => p.Admin)
                .HasPrincipalKey(p => new { p.IdUsuario, p.TipoUsuario })
                .HasForeignKey(d => new { d.IdAdministrador, d.TipoUsuario })
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__ADMIN__5629CD9C");
        });

        modelBuilder.Entity<Album>(entity =>
        {
            entity.HasKey(e => e.IdAlbum).HasName("PK__ALBUM__BF9C2A221BD6D96B");

            entity.ToTable("ALBUM");

            entity.HasIndex(e => new { e.IdAlbum, e.IdArtista }, "UQ__ALBUM__FF3EEBB16821E7F3").IsUnique();

            entity.Property(e => e.CaminhoFoto)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.DataLancamento).HasColumnType("datetime");
            entity.Property(e => e.NomeAlbum)
                .HasMaxLength(100)
                .IsUnicode(false);

            entity.HasOne(d => d.IdArtistaNavigation).WithMany(p => p.Album)
                .HasForeignKey(d => d.IdArtista)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__ALBUM__IdArtista__628FA481");
        });

        modelBuilder.Entity<Artista>(entity =>
        {
            entity.HasKey(e => e.IdArtista).HasName("PK__ARTISTA__0A2C19254ABC0708");

            entity.ToTable("ARTISTA");

            entity.HasIndex(e => e.Nome, "UQ__ARTISTA__7D8FE3B2A944123F").IsUnique();

            entity.Property(e => e.CaminhoFoto)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.Nome)
                .HasMaxLength(100)
                .IsUnicode(false);
        });

        modelBuilder.Entity<Musica>(entity =>
        {
            entity.HasKey(e => e.IdMusica).HasName("PK__MUSICA__F026ACA756138DF7");

            entity.ToTable("MUSICA");

            entity.Property(e => e.CaminhoAudio)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.CaminhoFoto)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.DataLancamento).HasColumnType("datetime");
            entity.Property(e => e.NomeMusica)
                .HasMaxLength(100)
                .IsUnicode(false);

            entity.HasOne(d => d.IdArtistaNavigation).WithMany(p => p.Musica)
                .HasForeignKey(d => d.IdArtista)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__MUSICA__IdArtist__656C112C");

            entity.HasOne(d => d.Album).WithMany(p => p.Musica)
                .HasPrincipalKey(p => new { p.IdAlbum, p.IdArtista })
                .HasForeignKey(d => new { d.IdAlbum, d.IdArtista })
                .HasConstraintName("FK__MUSICA__66603565");

            entity.HasMany(d => d.IdPlaylist).WithMany(p => p.IdMusica)
                .UsingEntity<MusicaPlaylist>(
                    r => r.HasOne(mp => mp.IdPlaylistNavigation).WithMany()
                        .HasForeignKey(mp => mp.IdPlaylist)
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK__MUSICA_PL__IdPla__6E01572D"),
                    l => l.HasOne(mp => mp.IdMusicaNavigation).WithMany()
                        .HasForeignKey(mp => mp.IdMusica)
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK__MUSICA_PL__IdMus__6D0D32F4"),
                    j =>
                    {
                        j.HasKey(mp => new { mp.IdMusica, mp.IdPlaylist }).HasName("PK__MUSICA_P__570C6384E52DB6DB");
                        j.ToTable("MUSICA_PLAYLIST");
                    });
        });

        modelBuilder.Entity<Ouvinte>(entity =>
        {
            entity.HasKey(e => e.IdOuvinte).HasName("PK__OUVINTE__FD677C5E3D22B0DA");

            entity.ToTable("OUVINTE");

            entity.Property(e => e.IdOuvinte).ValueGeneratedNever();
            entity.Property(e => e.Celular)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.CodVerifEmail)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.TipoUsuario)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValue("Ouvinte");

            entity.HasOne(d => d.Usuario).WithMany(p => p.Ouvinte)
                .HasPrincipalKey(p => new { p.IdUsuario, p.TipoUsuario })
                .HasForeignKey(d => new { d.IdOuvinte, d.TipoUsuario })
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__OUVINTE__5BE2A6F2");

            entity.HasMany(d => d.IdAlbum).WithMany(p => p.IdOuvinte)
                .UsingEntity<Dictionary<string, object>>(
                    "FavoritoAlbum",
                    r => r.HasOne<Album>().WithMany()
                        .HasForeignKey("IdAlbum")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK__FAVORITO___IdAlb__76969D2E"),
                    l => l.HasOne<Ouvinte>().WithMany()
                        .HasForeignKey("IdOuvinte")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK__FAVORITO___IdOuv__75A278F5"),
                    j =>
                    {
                        j.HasKey("IdOuvinte", "IdAlbum").HasName("PK__FAVORITO__C69EBEFCA872FF9C");
                        j.ToTable("FAVORITO_ALBUM");
                    });

            entity.HasMany(d => d.IdMusica).WithMany(p => p.IdOuvinte)
                .UsingEntity<Dictionary<string, object>>(
                    "FavoritoMusica",
                    r => r.HasOne<Musica>().WithMany()
                        .HasForeignKey("IdMusica")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK__FAVORITO___IdMus__7A672E12"),
                    l => l.HasOne<Ouvinte>().WithMany()
                        .HasForeignKey("IdOuvinte")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK__FAVORITO___IdOuv__797309D9"),
                    j =>
                    {
                        j.HasKey("IdOuvinte", "IdMusica").HasName("PK__FAVORITO__92651694BFBB7165");
                        j.ToTable("FAVORITO_MUSICA");
                    });
        });

        modelBuilder.Entity<Playlist>(entity =>
        {
            entity.HasKey(e => e.IdPlaylist).HasName("PK__PLAYLIST__72ACF23B3356A915");

            entity.ToTable("PLAYLIST");

            entity.Property(e => e.DataCriacao)
                .HasDefaultValueSql("(getutcdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Descricao)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.Nome)
                .HasMaxLength(20)
                .IsUnicode(false);
        });

        modelBuilder.Entity<Seguidor>(entity =>
        {
            entity.HasKey(e => new { e.IdOuvinte, e.IdArtista }).HasName("PK__SEGUIDOR__BDC5BDCC2F2460CB");

            entity.ToTable("SEGUIDOR");

            entity.Property(e => e.DataSeguir).HasDefaultValueSql("(sysutcdatetime())");

            entity.HasOne(d => d.IdArtistaNavigation).WithMany(p => p.Seguidor)
                .HasForeignKey(d => d.IdArtista)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__SEGUIDOR__IdArti__71D1E811");

            entity.HasOne(d => d.IdOuvinteNavigation).WithMany(p => p.Seguidor)
                .HasForeignKey(d => d.IdOuvinte)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__SEGUIDOR__IdOuvi__70DDC3D8");
        });

        modelBuilder.Entity<Usuario>(entity =>
        {
            entity.HasKey(e => e.IdUsuario).HasName("PK__USUARIO__5B65BF97AD78E7AC");

            entity.ToTable("USUARIO");

            entity.HasIndex(e => e.Email, "UQ__USUARIO__A9D1053400DE5501").IsUnique();

            entity.HasIndex(e => new { e.IdUsuario, e.TipoUsuario }, "UQ__USUARIO__FE4AC1AC5D51178F").IsUnique();

            entity.Property(e => e.CaminhoFoto)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.DataCadastro)
                .HasDefaultValueSql("(getutcdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Email)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.Genero)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Nome)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.SenhaHash)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.TipoUsuario)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValue("Ouvinte");
        });

        modelBuilder.Entity<VwArtistaComSeguidores>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("vw_ArtistaComSeguidores");

            entity.Property(e => e.CaminhoFoto)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.IdArtista).ValueGeneratedOnAdd();
            entity.Property(e => e.Nome)
                .HasMaxLength(100)
                .IsUnicode(false);
        });

        modelBuilder.Entity<VwPlaylistComQuantidade>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("vw_PlaylistComQuantidade");

            entity.Property(e => e.DataCriacao).HasColumnType("datetime");
            entity.Property(e => e.Descricao)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.IdPlaylist).ValueGeneratedOnAdd();
            entity.Property(e => e.Nome)
                .HasMaxLength(20)
                .IsUnicode(false);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
