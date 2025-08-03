using WebAppHabitudesModeAgent.Models;

namespace WebAppHabitudesModeAgent.Services
{
    public interface IHabitudesService
    {
        Task<IEnumerable<Habitude>> GetAllHabitudesAsync();
        Task<Habitude?> GetHabitudeByIdAsync(int id);
        Task<Habitude> CreateHabitudeAsync(Habitude habitude);
        Task<bool> UpdateHabitudeAsync(int id, Habitude habitude);
        Task<bool> DeleteHabitudeAsync(int id);
        Task<bool> UpdateDerniereSaisieAsync(int id);
        Task<bool> HabitudeExistsAsync(int id);
    }
}