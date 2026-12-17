using MicroserviceSongControllerV5.Models;
using MicroserviceSongControllerV5.Services;
using Microsoft.AspNetCore.Mvc;

namespace MicroserviceSongControllerV5.Controllers
{
    /// <summary>
    /// Controlador REST basado en controladores para la gestión (CRUD) de canciones
    /// sobre la tabla TBL_SONG. No accede directamente a la base de datos: delega
    /// toda la lógica en <see cref="ISongService"/>, inyectado por el contenedor DI.
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    public class SongController : ControllerBase
    {
        private readonly ISongService _songService;
        private readonly ILogger<SongController> _logger;

        /// <summary>
        /// Constructor con inyección de dependencias del servicio de canciones y del logger.
        /// </summary>
        /// <param name="songService">Servicio de negocio de canciones.</param>
        /// <param name="logger">Logger para registrar errores internos.</param>
        public SongController(ISongService songService, ILogger<SongController> logger)
        {
            _songService = songService;
            _logger = logger;
        }

        /// <summary>
        /// READ – Obtiene todas las canciones registradas.
        /// </summary>
        /// <returns>200 OK con la lista de canciones.</returns>
        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<Song>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<IEnumerable<Song>>> GetAll()
        {
            try
            {
                var songs = await _songService.GetAllSongsAsync();
                return Ok(songs);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener la lista de canciones.");
                return Problem(
                    statusCode: StatusCodes.Status500InternalServerError,
                    title: "Error interno del servidor",
                    detail: "Ocurrió un error interno al consultar las canciones.");
            }
        }

        /// <summary>
        /// READ – Obtiene una canción por su identificador (ID_SONG).
        /// </summary>
        /// <param name="id">Identificador de la canción.</param>
        /// <returns>200 OK con la canción, o 404 Not Found si no existe.</returns>
        [HttpGet("{id:int}")]
        [ProducesResponseType(typeof(Song), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<Song>> GetById(int id)
        {
            try
            {
                var song = await _songService.GetSongByIdAsync(id);

                if (song is null)
                {
                    return Problem(
                        statusCode: StatusCodes.Status404NotFound,
                        title: "Canción no encontrada",
                        detail: $"No se encontró la canción con ID {id}.");
                }

                return Ok(song);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener la canción con ID {SongId}.", id);
                return Problem(
                    statusCode: StatusCodes.Status500InternalServerError,
                    title: "Error interno del servidor",
                    detail: "Ocurrió un error interno al consultar la canción.");
            }
        }

        /// <summary>
        /// CREATE – Registra una nueva canción. El ID_SONG lo genera SQL Server (IDENTITY).
        /// </summary>
        /// <param name="song">Datos de la canción: songName, songPath y plays (opcional).</param>
        /// <returns>
        /// 201 Created con la canción creada y el encabezado Location,
        /// o 400 Bad Request si los datos no son válidos.
        /// </returns>
        [HttpPost]
        [ProducesResponseType(typeof(Song), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<Song>> Create([FromBody] Song song)
        {
            // [ApiController] valida automáticamente las Data Annotations de Song
            // y devuelve 400 Bad Request con el detalle si los datos son inválidos.
            try
            {
                var createdSong = await _songService.CreateSongAsync(song);

                // 201 Created con Location apuntando a GET api/Song/{id}.
                return CreatedAtAction(
                    actionName: nameof(GetById),
                    routeValues: new { id = createdSong.IdSong },
                    value: createdSong);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al registrar una nueva canción.");
                return Problem(
                    statusCode: StatusCodes.Status500InternalServerError,
                    title: "Error interno del servidor",
                    detail: "Ocurrió un error interno al registrar la canción.");
            }
        }

        /// <summary>
        /// UPDATE – Actualiza los campos SONG_NAME, SONG_PATH y PLAYS de una canción existente.
        /// El identificador se toma de la ruta y nunca se modifica.
        /// </summary>
        /// <param name="id">Identificador de la canción a actualizar (ID_SONG).</param>
        /// <param name="song">Nuevos valores para songName, songPath y plays.</param>
        /// <returns>
        /// 204 No Content si se actualizó; 400 Bad Request si los datos son inválidos;
        /// 404 Not Found si la canción no existe.
        /// </returns>
        [HttpPut("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Update(int id, [FromBody] Song song)
        {
            try
            {
                var updated = await _songService.UpdateSongAsync(id, song);

                if (!updated)
                {
                    return Problem(
                        statusCode: StatusCodes.Status404NotFound,
                        title: "Canción no encontrada",
                        detail: $"No se encontró la canción con ID {id}.");
                }

                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al actualizar la canción con ID {SongId}.", id);
                return Problem(
                    statusCode: StatusCodes.Status500InternalServerError,
                    title: "Error interno del servidor",
                    detail: "Ocurrió un error interno al actualizar la canción.");
            }
        }

        /// <summary>
        /// DELETE – Elimina una canción existente por su identificador.
        /// </summary>
        /// <param name="id">Identificador de la canción a eliminar (ID_SONG).</param>
        /// <returns>
        /// 204 No Content si se eliminó, o 404 Not Found si la canción no existe.
        /// </returns>
        [HttpDelete("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var deleted = await _songService.DeleteSongAsync(id);

                if (!deleted)
                {
                    return Problem(
                        statusCode: StatusCodes.Status404NotFound,
                        title: "Canción no encontrada",
                        detail: $"No se encontró la canción con ID {id}.");
                }

                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al eliminar la canción con ID {SongId}.", id);
                return Problem(
                    statusCode: StatusCodes.Status500InternalServerError,
                    title: "Error interno del servidor",
                    detail: "Ocurrió un error interno al eliminar la canción.");
            }
        }
    }
}
