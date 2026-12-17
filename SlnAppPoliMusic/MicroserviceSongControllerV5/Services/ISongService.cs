using MicroserviceSongControllerV5.Models;

namespace MicroserviceSongControllerV5.Services
{
    /// <summary>
    /// Contrato de la lógica de negocio para la gestión (CRUD) de canciones.
    /// El controlador depende de esta abstracción y no del acceso a datos.
    /// </summary>
    public interface ISongService
    {
        /// <summary>
        /// Obtiene todas las canciones registradas en la tabla TBL_SONG.
        /// </summary>
        /// <returns>Colección de canciones.</returns>
        Task<IEnumerable<Song>> GetAllSongsAsync();

        /// <summary>
        /// Obtiene una canción por su identificador (ID_SONG).
        /// </summary>
        /// <param name="id">Identificador de la canción.</param>
        /// <returns>La canción encontrada o null si no existe.</returns>
        Task<Song?> GetSongByIdAsync(int id);

        /// <summary>
        /// Registra una nueva canción; la base de datos genera el ID_SONG (IDENTITY).
        /// </summary>
        /// <param name="song">Datos de la canción a registrar.</param>
        /// <returns>La canción creada con su identificador generado.</returns>
        Task<Song> CreateSongAsync(Song song);

        /// <summary>
        /// Actualiza los campos editables (SONG_NAME, SONG_PATH y PLAYS) de una canción existente.
        /// El identificador ID_SONG no se modifica.
        /// </summary>
        /// <param name="id">Identificador de la canción a actualizar.</param>
        /// <param name="song">Nuevos datos de la canción.</param>
        /// <returns>true si la canción existía y se actualizó; false si no existe.</returns>
        Task<bool> UpdateSongAsync(int id, Song song);

        /// <summary>
        /// Elimina una canción existente por su identificador.
        /// </summary>
        /// <param name="id">Identificador de la canción a eliminar.</param>
        /// <returns>true si la canción existía y se eliminó; false si no existe.</returns>
        Task<bool> DeleteSongAsync(int id);
    }
}
