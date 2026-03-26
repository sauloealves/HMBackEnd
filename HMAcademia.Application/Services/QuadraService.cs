using HMAcademia.Application.DTOs;
using HMAcademia.Application.Interfaces;
using HMAcademia.Domain.Interfaces;

namespace HMAcademia.Application.Services;

public class QuadraService : IQuadraService
{
    private readonly IUnitOfWork _uow;

    public QuadraService(IUnitOfWork uow)
    {
        _uow = uow;
    }

    public async Task<IEnumerable<QuadraDto>> GetAllAsync()
    {
        var quadras = await _uow.Quadras.GetAllAsync();
        return quadras.Select(q => new QuadraDto
        {
            Id = q.Id,
            Nome = q.Nome,
            Tipo = q.Tipo,
            ImagemUrl = q.ImagemUrl,
            Status = q.Status
        });
    }
}
