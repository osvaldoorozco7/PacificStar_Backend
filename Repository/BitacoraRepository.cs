using Microsoft.EntityFrameworkCore;
using PacificStarBackend.Data;
using PacificStarBackend.Models;
using PacificStarBackend.Repository.Interfaces;

namespace PacificStarBackend.Repository
{
    public class BitacoraRepository : IBitacoraRepository
    {
        private readonly PacificStarDbContext _context;

        public BitacoraRepository(PacificStarDbContext context)
        {
            _context = context;
        }

        public async Task<List<Bitacora>> GetAllAsync()
        {
            return await _context.Bitacoras
                .Include(b => b.Unidad)
                .ToListAsync();
        }

        public async Task<Bitacora?> GetByIdAsync(int id)
        {
            return await _context.Bitacoras
                .Include(b => b.Unidad)
                .FirstOrDefaultAsync(b => b.Id == id);
        }

        public async Task<Bitacora> AddAsync(Bitacora bitacora)
        {
            _context.Bitacoras.Add(bitacora);

            await _context.SaveChangesAsync();

            return bitacora;
        }

        public async Task UpdateAsync(Bitacora bitacora)
        {
            _context.Bitacoras.Update(bitacora);

            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var bitacora = await _context.Bitacoras.FindAsync(id);

            if (bitacora == null)
                return;

            _context.Bitacoras.Remove(bitacora);

            await _context.SaveChangesAsync();
        }

        public async Task<(List<Bitacora> Items, int TotalItems)> GetBitacorasAsync(DateTime? fechaInicio, DateTime? fechaFin, int? numeroUnidad, int page, int pageSize)
        {
            var query = _context.Bitacoras
                .AsNoTracking()
                .AsQueryable();

            // Filtrar por fecha inicial
            if (fechaInicio.HasValue)
            {
                query = query.Where(b =>
                    b.Fecha >= fechaInicio.Value.Date);
            }

            // Filtrar por fecha final, incluyendo todo ese día
            if (fechaFin.HasValue)
            {
                var fechaFinalExclusiva = fechaFin.Value.Date.AddDays(1);

                query = query.Where(b =>
                    b.Fecha < fechaFinalExclusiva);
            }

            // Filtrar por número de unidad
            if (numeroUnidad.HasValue)
            {
                query = query.Where(b =>
                    b.NumeroUnidad == numeroUnidad.Value);
            }

            // Obtener el total después de aplicar los filtros
            var totalItems = await query.CountAsync();

            // Obtener únicamente los registros de la página solicitada
            var items = await query
                .OrderByDescending(b => b.Fecha)
                .ThenByDescending(b => b.Id)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return (items, totalItems);
        }
    }
}
