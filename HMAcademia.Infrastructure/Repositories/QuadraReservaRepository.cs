using HMAcademia.Domain.Entities;
using HMAcademia.Domain.Interfaces;
using HMAcademia.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace HMAcademia.Infrastructure.Repositories;

public class QuadraRepository : Repository<Quadra>, IQuadraRepository
{
    public QuadraRepository(HMAcademiaDbContext context) : base(context) { }
}

public class ReservaRepository : Repository<Reserva>, IReservaRepository
{
    public ReservaRepository(HMAcademiaDbContext context) : base(context) { }

    public async Task<IEnumerable<Reserva>> GetByDateAsync(DateTime date)
    {
        return await _dbSet
            .Include(r => r.Quadra)
            .Include(r => r.Aluno)
            .Where(r => r.Data.Date == date.Date)
            .OrderBy(r => r.HorarioInicio)
            .ToListAsync();
    }

    public async Task<IEnumerable<Reserva>> GetByAlunoIdAsync(Guid alunoId)
    {
        return await _dbSet
            .Include(r => r.Quadra)
            .Where(r => r.AlunoId == alunoId)
            .OrderByDescending(r => r.Data)
            .ThenByDescending(r => r.HorarioInicio)
            .ToListAsync();
    }

    public async Task<bool> HasConflictAsync(Guid quadraId, DateTime date, TimeSpan inicio, TimeSpan fim)
    {
        return await _dbSet.AnyAsync(r => 
            r.QuadraId == quadraId && 
            r.Data.Date == date.Date && 
            r.Status != Domain.Enums.StatusReserva.Cancelada &&
            ((inicio >= r.HorarioInicio && inicio < r.HorarioFim) ||
             (fim > r.HorarioInicio && fim <= r.HorarioFim) ||
             (inicio <= r.HorarioInicio && fim >= r.HorarioFim)));
    }
}
