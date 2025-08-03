using Microsoft.EntityFrameworkCore;
using WebAppHabitudesModeAgent.Data;
using WebAppHabitudesModeAgent.Models;

namespace WebAppHabitudesModeAgent.Services
{
    public class HabitudesService : IHabitudesService
    {
        private readonly HabitudesContext _context;
        private readonly ILogger<HabitudesService> _logger;

        public HabitudesService(HabitudesContext context, ILogger<HabitudesService> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<IEnumerable<Habitude>> GetAllHabitudesAsync()
        {
            try
            {
                _logger.LogInformation("Récupération de toutes les habitudes");
                return await _context.Habitudes.ToListAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erreur lors de la récupération des habitudes");
                throw;
            }
        }

        public async Task<Habitude?> GetHabitudeByIdAsync(int id)
        {
            try
            {
                _logger.LogInformation("Récupération de l'habitude avec l'ID {Id}", id);
                return await _context.Habitudes.FindAsync(id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erreur lors de la récupération de l'habitude {Id}", id);
                throw;
            }
        }

        public async Task<Habitude> CreateHabitudeAsync(Habitude habitude)
        {
            try
            {
                _logger.LogInformation("Création d'une nouvelle habitude: {Nom}", habitude.Nom);
                
                // Validation métier
                await ValidateHabitudeAsync(habitude);
                
                _context.Habitudes.Add(habitude);
                await _context.SaveChangesAsync();
                
                _logger.LogInformation("Habitude créée avec succès avec l'ID {Id}", habitude.Id);
                return habitude;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erreur lors de la création de l'habitude {Nom}", habitude.Nom);
                throw;
            }
        }

        public async Task<bool> UpdateHabitudeAsync(int id, Habitude habitude)
        {
            try
            {
                _logger.LogInformation("Mise à jour de l'habitude avec l'ID {Id}", id);
                
                // Validation métier
                await ValidateHabitudeAsync(habitude);
                
                var existingHabitude = await _context.Habitudes.FindAsync(id);
                if (existingHabitude == null)
                {
                    _logger.LogWarning("Tentative de mise à jour d'une habitude inexistante avec l'ID {Id}", id);
                    return false;
                }

                // Mise à jour des propriétés
                existingHabitude.Nom = habitude.Nom;
                existingHabitude.Frequence = habitude.Frequence;
                existingHabitude.Notes = habitude.Notes;
                existingHabitude.DerniereSaisie = habitude.DerniereSaisie;

                await _context.SaveChangesAsync();
                
                _logger.LogInformation("Habitude {Id} mise à jour avec succès", id);
                return true;
            }
            catch (DbUpdateConcurrencyException ex)
            {
                _logger.LogError(ex, "Conflit de concurrence lors de la mise à jour de l'habitude {Id}", id);
                
                if (!await HabitudeExistsAsync(id))
                {
                    return false;
                }
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erreur lors de la mise à jour de l'habitude {Id}", id);
                throw;
            }
        }

        public async Task<bool> DeleteHabitudeAsync(int id)
        {
            try
            {
                _logger.LogInformation("Suppression de l'habitude avec l'ID {Id}", id);
                
                var habitude = await _context.Habitudes.FindAsync(id);
                if (habitude == null)
                {
                    _logger.LogWarning("Tentative de suppression d'une habitude inexistante avec l'ID {Id}", id);
                    return false;
                }

                _context.Habitudes.Remove(habitude);
                await _context.SaveChangesAsync();
                
                _logger.LogInformation("Habitude {Id} supprimée avec succès", id);
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erreur lors de la suppression de l'habitude {Id}", id);
                throw;
            }
        }

        public async Task<bool> UpdateDerniereSaisieAsync(int id)
        {
            try
            {
                _logger.LogInformation("Mise à jour de la dernière saisie pour l'habitude {Id}", id);
                
                var habitude = await _context.Habitudes.FindAsync(id);
                if (habitude == null)
                {
                    _logger.LogWarning("Tentative de mise à jour de la dernière saisie pour une habitude inexistante avec l'ID {Id}", id);
                    return false;
                }

                habitude.DerniereSaisie = DateTime.Now;
                await _context.SaveChangesAsync();
                
                _logger.LogInformation("Dernière saisie mise à jour pour l'habitude {Id} à {Date}", id, habitude.DerniereSaisie);
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erreur lors de la mise à jour de la dernière saisie pour l'habitude {Id}", id);
                throw;
            }
        }

        public async Task<bool> HabitudeExistsAsync(int id)
        {
            try
            {
                return await _context.Habitudes.AnyAsync(e => e.Id == id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erreur lors de la vérification de l'existence de l'habitude {Id}", id);
                throw;
            }
        }

        private async Task ValidateHabitudeAsync(Habitude habitude)
        {
            // Validation métier : vérifier l'unicité du nom d'habitude
            var existingHabitude = await _context.Habitudes
                .FirstOrDefaultAsync(h => h.Nom.ToLower() == habitude.Nom.ToLower() && h.Id != habitude.Id);
            
            if (existingHabitude != null)
            {
                _logger.LogWarning("Tentative de création/modification d'une habitude avec un nom déjà existant: {Nom}", habitude.Nom);
                throw new InvalidOperationException($"Une habitude avec le nom '{habitude.Nom}' existe déjà.");
            }

            // Validation métier : vérifier que la fréquence est valide
            var frequencesValides = new[] { "Quotidien", "Hebdomadaire", "Mensuel", "Occasionnel" };
            if (!frequencesValides.Contains(habitude.Frequence, StringComparer.OrdinalIgnoreCase))
            {
                _logger.LogWarning("Fréquence invalide fournie: {Frequence}", habitude.Frequence);
                throw new ArgumentException($"La fréquence '{habitude.Frequence}' n'est pas valide. Fréquences autorisées: {string.Join(", ", frequencesValides)}");
            }

            // Validation métier : vérifier que le nom n'est pas vide ou trop court
            if (string.IsNullOrWhiteSpace(habitude.Nom) || habitude.Nom.Length < 3)
            {
                _logger.LogWarning("Nom d'habitude invalide: {Nom}", habitude.Nom);
                throw new ArgumentException("Le nom de l'habitude doit contenir au moins 3 caractères.");
            }
        }
    }
}