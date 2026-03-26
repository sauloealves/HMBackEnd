using HMAcademia.Domain.Entities;

namespace HMAcademia.Domain.Interfaces;

public interface IAlunoRepository : IRepository<Aluno>
{
    Task<Aluno?> GetByEmailAsync(string email);
    Task<IEnumerable<Aluno>> GetRankingAsync();
}
