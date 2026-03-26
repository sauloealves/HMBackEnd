using HMAcademia.Domain.Entities;

namespace HMAcademia.Domain.Interfaces;

public interface IQuadraRepository : IRepository<Quadra>
{
}

public interface IReservaRepository : IRepository<Reserva>
{
    Task<IEnumerable<Reserva>> GetByDateAsync(DateTime date);
    Task<IEnumerable<Reserva>> GetByAlunoIdAsync(Guid alunoId);
    Task<bool> HasConflictAsync(Guid quadraId, DateTime date, TimeSpan inicio, TimeSpan fim);
}

public interface IJogoRepository : IRepository<Jogo>
{
    Task<IEnumerable<Jogo>> GetByAlunoIdAsync(Guid alunoId);
}

public interface ITorneioRepository : IRepository<Torneio>
{
}

public interface IUnitOfWork
{
    IAlunoRepository Alunos { get; }
    IQuadraRepository Quadras { get; }
    IReservaRepository Reservas { get; }
    IJogoRepository Jogos { get; }
    ITorneioRepository Torneios { get; }
    
    Task<int> CommitAsync();
}
