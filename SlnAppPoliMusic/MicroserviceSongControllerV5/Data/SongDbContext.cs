using MicroserviceSongControllerV5.Models;
using Microsoft.EntityFrameworkCore;

namespace MicroserviceSongControllerV5.Data
{
    /// <summary>
    /// Contexto de Entity Framework Core que mapea la entidad <see cref="Song"/>
    /// con la tabla existente TBL_SONG de la base de datos BDD_PoliMusic_Song.
    /// </summary>
    public class SongDbContext : DbContext
    {
        /// <summary>
        /// Constructor que recibe las opciones (cadena de conexión y proveedor SQL Server)
        /// configuradas mediante inyección de dependencias en Program.cs.
        /// </summary>
        /// <param name="options">Opciones de configuración del DbContext.</param>
        public SongDbContext(DbContextOptions<SongDbContext> options) : base(options)
        {
        }

        /// <summary>
        /// Conjunto de canciones sobre el que se ejecutan las operaciones
        /// SELECT, INSERT, UPDATE y DELETE de la tabla TBL_SONG.
        /// </summary>
        public DbSet<Song> Songs => Set<Song>();

        /// <summary>
        /// Configuración Fluent API del mapeo objeto-relacional.
        /// Se respeta exactamente la estructura de la tabla existente TBL_SONG:
        /// no se generan migraciones ni una tabla con columnas distintas.
        /// </summary>
        /// <param name="modelBuilder">Constructor del modelo de EF Core.</param>
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Song>(entity =>
            {
                // Nombre exacto de la tabla en SQL Server.
                entity.ToTable("TBL_SONG");

                // Clave primaria: restricción PK_TBL_SONG sobre la columna ID_SONG.
                entity.HasKey(song => song.IdSong)
                      .HasName("PK_TBL_SONG");

                // ID_SONG int IDENTITY(1,1) NOT NULL.
                // ValueGeneratedOnAdd indica a EF Core que SQL Server genera el valor
                // y que la columna no se incluye en los INSERT.
                entity.Property(song => song.IdSong)
                      .HasColumnName("ID_SONG")
                      .HasColumnType("int")
                      .ValueGeneratedOnAdd();

                // SONG_NAME varchar(50) NOT NULL (varchar no Unicode: IsUnicode(false)).
                entity.Property(song => song.SongName)
                      .HasColumnName("SONG_NAME")
                      .HasColumnType("varchar(50)")
                      .HasMaxLength(50)
                      .IsUnicode(false)
                      .IsRequired();

                // SONG_PATH varchar(255) NOT NULL (varchar no Unicode: IsUnicode(false)).
                entity.Property(song => song.SongPath)
                      .HasColumnName("SONG_PATH")
                      .HasColumnType("varchar(255)")
                      .HasMaxLength(255)
                      .IsUnicode(false)
                      .IsRequired();

                // PLAYS int NULL (columna opcional, admite valores nulos).
                entity.Property(song => song.Plays)
                      .HasColumnName("PLAYS")
                      .HasColumnType("int")
                      .IsRequired(false);
            });
        }
    }
}
