using HMAcademia.Domain.Interfaces;
using HMAcademia.Infrastructure.Data;

namespace HMAcademia.Infrastructure.Repositories;

public class UnitOfWork : IUnitOfWork
{
    private readonly HMAcademiaDbContext _context;

    public UnitOfWork(HMAcademiaDbContext context)
    {
        _context = context;
        Alunos = new AlunoRepository(context);
        Quadras = new QuadraRepository(context);
        Reservas = new ReservaRepository(context);
        Jogos = new JogoRepository(context);
        Torneios = new TorneioRepository(context);
    }

    public IAlunoRepository Alunos { get; private set; }
    public IQuadraRepository Quadras { get; private set; }
    public IReservaRepository Reservas { get; private set; }
    public IJogoRepository Jogos { get; private set; }
    public ITorneioRepository Torneios { get; private set; }

    public async Task<int> CommitAsync()
    {
        return await _context.SaveChangesAsync();
    }
}
