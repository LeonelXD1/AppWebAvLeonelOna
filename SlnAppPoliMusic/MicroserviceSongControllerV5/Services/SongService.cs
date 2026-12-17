using MicroserviceSongControllerV5.Data;
using MicroserviceSongControllerV5.Models;
using Microsoft.EntityFrameworkCore;

namespace MicroserviceSongControllerV5.Services
{
    /// <summary>
    /// Implementación de <see cref="ISongService"/> utilizando Entity Framework Core
    /// sobre el contexto <see cref="SongDbContext"/> (tabla TBL_SONG de SQL Server).
    /// </summary>
    public class SongService : ISongService
    {
        private readonly SongDbContext _context;

        /// <summary>
        /// Constructor con inyección de dependencias del contexto de datos.
        /// </summary>
        /// <param name="context">Contexto de EF Core configurado con SQL Server.</param>
        public SongService(SongDbContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        /// <summary>
        /// Obtiene todas las canciones ordenadas por ID_SONG.
        /// Se usa AsNoTracking porque es una consulta de solo lectura.
        /// </summary>
        /// <returns>Lista de canciones.</returns>
        public async Task<IEnumerable<Song>> GetAllSongsAsync()
        {
            return await _context.Songs
                .AsNoTracking()
                .OrderBy(song => song.IdSong)
                .ToListAsync();
        }

        /// <summary>
        /// Busca una canción por su identificador (ID_SONG).
        /// </summary>
        /// <param name="id">Identificador de la canción.</param>
        /// <returns>La canción encontrada o null si no existe.</returns>
        public async Task<Song?> GetSongByIdAsync(int id)
        {
            return await _context.Songs
                .AsNoTracking()
                .FirstOrDefaultAsync(song => song.IdSong == id);
        }

        /// <summary>
        /// Registra una nueva canción. Fuerza ID_SONG a 0 para que EF Core omita la
        /// columna en el INSERT y SQL Server genere el valor mediante IDENTITY(1,1).
        /// </summary>
        /// <param name="song">Datos de la canción a registrar.</param>
        /// <returns>La canción creada con el ID_SONG generado por la base de datos.</returns>
        public async Task<Song> CreateSongAsync(Song song)
        {
            ArgumentNullException.ThrowIfNull(song);

            // ID_SONG es IDENTITY: se ignora cualquier valor enviado por el cliente
            // para que el identificador siempre sea generado por SQL Server.
            song.IdSong = 0;

            await _context.Songs.AddAsync(song);
            await _context.SaveChangesAsync();

            return song;
        }

        /// <summary>
        /// Actualiza una canción existente. Primero valida que el registro exista;
        /// únicamente modifica SONG_NAME, SONG_PATH y PLAYS (ID_SONG nunca se modifica).
        /// </summary>
        /// <param name="id">Identificador de la canción a actualizar.</param>
        /// <param name="song">Nuevos datos de la canción.</param>
        /// <returns>true si se actualizó; false si la canción no existe.</returns>
        public async Task<bool> UpdateSongAsync(int id, Song song)
        {
            ArgumentNullException.ThrowIfNull(song);

            var existingSong = await _context.Songs
                .FirstOrDefaultAsync(s => s.IdSong == id);

            if (existingSong is null)
            {
                return false;
            }

            // Solo se actualizan los campos editables; ID_SONG permanece intacto.
            existingSong.SongName = song.SongName;
            existingSong.SongPath = song.SongPath;
            existingSong.Plays = song.Plays;

            await _context.SaveChangesAsync();

            return true;
        }

        /// <summary>
        /// Elimina una canción existente. Primero valida que el registro exista.
        /// </summary>
        /// <param name="id">Identificador de la canción a eliminar.</param>
        /// <returns>true si se eliminó; false si la canción no existe.</returns>
        public async Task<bool> DeleteSongAsync(int id)
        {
            var existingSong = await _context.Songs
                .FirstOrDefaultAsync(s => s.IdSong == id);

            if (existingSong is null)
            {
                return false;
            }

            _context.Songs.Remove(existingSong);
            await _context.SaveChangesAsync();

            return true;
        }
    }
}
