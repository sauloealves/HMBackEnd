using HMAcademia.Domain.Enums;

namespace HMAcademia.Domain.Entities;

public class Quadra
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Nome { get; set; } = string.Empty;
    public TipoQuadra Tipo { get; set; }
    public string ImagemUrl { get; set; } = string.Empty;
    public StatusQuadra Status { get; set; } = StatusQuadra.Disponivel;

    // Relacionamentos
    public ICollection<Reserva> Reservas { get; set; } = new List<Reserva>();
}
