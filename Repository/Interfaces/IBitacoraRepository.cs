using PacificStarBackend.Models;

namespace PacificStarBackend.Repository.Interfaces
{
    public interface IBitacoraRepository
    {
        Task<List<Bitacora>> GetAllAsync();

        Task<Bitacora?> GetByIdAsync(int id);

        Task<Bitacora> AddAsync(Bitacora bitacora);

        Task UpdateAsync(Bitacora bitacora);

        Task DeleteAsync(int id);
        Task<(List<Bitacora> Items, int TotalItems)> GetBitacorasAsync(
            DateTime? fechaInicio,
            DateTime? fechaFin,
            int? numeroUnidad,
            int page,
            int pageSize
        );
    }
}
