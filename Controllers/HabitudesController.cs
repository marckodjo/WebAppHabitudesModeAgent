using Microsoft.AspNetCore.Mvc;
using WebAppHabitudesModeAgent.Models;
using WebAppHabitudesModeAgent.Services;

namespace WebAppHabitudesModeAgent.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class HabitudesController : ControllerBase
    {
        private readonly IHabitudesService _habitudesService;
        private readonly ILogger<HabitudesController> _logger;

        public HabitudesController(IHabitudesService habitudesService, ILogger<HabitudesController> logger)
        {
            _habitudesService = habitudesService;
            _logger = logger;
        }

        // GET: api/habitudes
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Habitude>>> GetHabitudes()
        {
            try
            {
                var habitudes = await _habitudesService.GetAllHabitudesAsync();
                return Ok(habitudes);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erreur lors de la récupération des habitudes via le contrôleur");
                return StatusCode(500, "Erreur interne du serveur");
            }
        }

        // GET: api/habitudes/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Habitude>> GetHabitude(int id)
        {
            try
            {
                var habitude = await _habitudesService.GetHabitudeByIdAsync(id);

                if (habitude == null)
                {
                    return NotFound($"Habitude avec l'ID {id} non trouvée");
                }

                return Ok(habitude);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erreur lors de la récupération de l'habitude {Id} via le contrôleur", id);
                return StatusCode(500, "Erreur interne du serveur");
            }
        }

        // POST: api/habitudes
        [HttpPost]
        public async Task<ActionResult<Habitude>> CreateHabitude(Habitude habitude)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var createdHabitude = await _habitudesService.CreateHabitudeAsync(habitude);
                return CreatedAtAction(nameof(GetHabitude), new { id = createdHabitude.Id }, createdHabitude);
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogWarning(ex, "Violation de règle métier lors de la création d'une habitude");
                return Conflict(new { message = ex.Message });
            }
            catch (ArgumentException ex)
            {
                _logger.LogWarning(ex, "Données invalides lors de la création d'une habitude");
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erreur lors de la création de l'habitude via le contrôleur");
                return StatusCode(500, "Erreur interne du serveur");
            }
        }

        // PUT: api/habitudes/5
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateHabitude(int id, Habitude habitude)
        {
            try
            {
                if (id != habitude.Id)
                {
                    return BadRequest("L'ID dans l'URL ne correspond pas à l'ID de l'habitude");
                }

                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var result = await _habitudesService.UpdateHabitudeAsync(id, habitude);
                
                if (!result)
                {
                    return NotFound($"Habitude avec l'ID {id} non trouvée");
                }

                return NoContent();
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogWarning(ex, "Violation de règle métier lors de la mise à jour de l'habitude {Id}", id);
                return Conflict(new { message = ex.Message });
            }
            catch (ArgumentException ex)
            {
                _logger.LogWarning(ex, "Données invalides lors de la mise à jour de l'habitude {Id}", id);
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erreur lors de la mise à jour de l'habitude {Id} via le contrôleur", id);
                return StatusCode(500, "Erreur interne du serveur");
            }
        }

        // DELETE: api/habitudes/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteHabITUDE(int id)
        {
            try
            {
                var result = await _habitudesService.DeleteHabitudeAsync(id);
                
                if (!result)
                {
                    return NotFound($"Habitude avec l'ID {id} non trouvée");
                }

                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erreur lors de la suppression de l'habitude {Id} via le contrôleur", id);
                return StatusCode(500, "Erreur interne du serveur");
            }
        }

        // PATCH: api/habitudes/5/saisie
        [HttpPatch("{id}/saisie")]
        public async Task<IActionResult> UpdateDerniereSaisie(int id)
        {
            try
            {
                var result = await _habitudesService.UpdateDerniereSaisieAsync(id);
                
                if (!result)
                {
                    return NotFound($"Habitude avec l'ID {id} non trouvée");
                }

                // Récupérer l'habitude mise à jour pour retourner la nouvelle date
                var habitude = await _habitudesService.GetHabitudeByIdAsync(id);
                return Ok(new { message = "Date de dernière saisie mise à jour", derniereSaisie = habitude?.DerniereSaisie });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erreur lors de la mise à jour de la dernière saisie pour l'habitude {Id} via le contrôleur", id);
                return StatusCode(500, "Erreur interne du serveur");
            }
        }
    }
}