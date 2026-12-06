using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OutputCaching;
using Portafolio.Application.DTOs;
using Portafolio.Application.Services;

namespace Portafolio.WebApi.Controllers.V1
{
    /// <summary>
    /// Controlador que expone la información del currículum de un perfil.
    /// </summary>
    [ApiController]
    [Route("api/v1/[controller]")]
    public class CurriculumController : ControllerBase
    {
        /// <summary>
        /// Nombre de la política de caché de salida usada por el currículum.
        /// </summary>
        public const string CachePolicy = "curriculum-cache";

        private readonly ICurriculumService _curriculumService;

        /// <summary>
        /// Inicializa una nueva instancia de <see cref="CurriculumController"/>.
        /// </summary>
        /// <param name="curriculumService">Servicio encargado de obtener el currículum.</param>
        public CurriculumController(ICurriculumService curriculumService)
        {
            _curriculumService = curriculumService;
        }

        /// <summary>
        /// Obtiene la información completa del primer currículum activo.
        /// </summary>
        /// <returns>
        /// Retorna el currículum completo, incluyendo información personal,
        /// experiencia, educación, habilidades, idiomas y demás secciones asociadas.
        /// </returns>
        [HttpGet]
        [OutputCache(PolicyName = CachePolicy)]
        [ProducesResponseType(typeof(CurriculumDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Get()
        {
            var curriculum = await _curriculumService.GetAsync();

            if (curriculum is null)
                return NotFound();

            return Ok(curriculum);
        }

        /// <summary>
        /// Obtiene la información completa del currículum asociado al perfil especificado.
        /// </summary>
        /// <param name="id">Identificador único del perfil.</param>
        /// <returns>
        /// Retorna el currículum completo del perfil, incluyendo información personal,
        /// experiencia, educación, habilidades, idiomas y demás secciones asociadas.
        /// </returns>
        [HttpGet("{id:guid}")]
        [OutputCache(PolicyName = CachePolicy)]
        [ProducesResponseType(typeof(CurriculumDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetById(Guid id)
        {
            var curriculum = await _curriculumService.GetByIdAsync(id);

            if (curriculum is null)
                return NotFound();

            return Ok(curriculum);
        }
    }
}
