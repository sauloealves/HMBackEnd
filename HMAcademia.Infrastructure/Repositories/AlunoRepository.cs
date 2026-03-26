using HMAcademia.Domain.Entities;
using HMAcademia.Domain.Interfaces;
using HMAcademia.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace HMAcademia.Infrastructure.Repositories;

public class AlunoRepository : Repository<Aluno>, IAlunoRepository
{
    public AlunoRepository(HMAcademiaDbContext context) : base(context) { }

    public async Task<Aluno?> GetByEmailAsync(string email)
    {
        return await _dbSet.FirstOrDefaultAsync(a => a.Email == email);
    }

    public async Task<IEnumerable<Aluno>> GetRankingAsync()
    {
        return await _dbSet
            .OrderByDescending(a => a.Vitorias)
            .ThenBy(a => a.Derrotas)
            .ToListAsync();
    }
}
