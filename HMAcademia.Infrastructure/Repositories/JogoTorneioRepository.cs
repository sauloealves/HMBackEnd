using HMAcademia.Domain.Entities;
using HMAcademia.Domain.Interfaces;
using HMAcademia.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace HMAcademia.Infrastructure.Repositories;

public class JogoRepository : Repository<Jogo>, IJogoRepository
{
    public JogoRepository(HMAcademiaDbContext context) : base(context) { }

    public async Task<IEnumerable<Jogo>> GetByAlunoIdAsync(Guid alunoId)
    {
        return await _dbSet
            .Include(j => j.Aluno1)
            .Include(j => j.Aluno2)
            .Where(j => j.Aluno1Id == alunoId || j.Aluno2Id == alunoId)
            .OrderByDescending(j => j.Data)
            .ToListAsync();
    }
}

public class TorneioRepository : Repository<Torneio>, ITorneioRepository
{
    public TorneioRepository(HMAcademiaDbContext context) : base(context) { }
}
