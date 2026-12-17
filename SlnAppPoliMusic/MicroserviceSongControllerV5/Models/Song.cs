using System.ComponentModel.DataAnnotations;

namespace MicroserviceSongControllerV5.Models
{
    /// <summary>
    /// Entidad que representa un registro de la tabla TBL_SONG de SQL Server.
    /// El mapeo físico (tabla, columnas, tipos de datos, longitudes, clave primaria
    /// e Identity) se configura con Fluent API en <see cref="Data.SongDbContext"/>.
    /// Las Data Annotations de esta clase se utilizan para validar los datos que
    /// llegan en el cuerpo de las solicitudes HTTP.
    /// </summary>
    public class Song
    {
        /// <summary>
        /// Clave primaria de la tabla (ID_SONG int IDENTITY(1,1) NOT NULL).
        /// La base de datos genera el valor automáticamente y no se modifica en las actualizaciones.
        /// </summary>
        public int IdSong { get; set; }

        /// <summary>
        /// Nombre de la canción (SONG_NAME varchar(50) NOT NULL).
        /// Obligatorio, no vacío y con un máximo de 50 caracteres.
        /// </summary>
        [Required(ErrorMessage = "El nombre de la canción (songName) es obligatorio.")]
        [StringLength(50, MinimumLength = 1, ErrorMessage = "El nombre de la canción debe tener entre 1 y 50 caracteres.")]
        public string SongName { get; set; } = string.Empty;

        /// <summary>
        /// Ruta o ubicación del archivo de audio (SONG_PATH varchar(255) NOT NULL).
        /// Obligatoria, no vacía y con un máximo de 255 caracteres.
        /// </summary>
        [Required(ErrorMessage = "La ruta de la canción (songPath) es obligatoria.")]
        [StringLength(255, MinimumLength = 1, ErrorMessage = "La ruta de la canción debe tener entre 1 y 255 caracteres.")]
        public string SongPath { get; set; } = string.Empty;

        /// <summary>
        /// Número de reproducciones (PLAYS int NULL).
        /// Es opcional y admite valores nulos.
        /// </summary>
        public int? Plays { get; set; }
    }
}
