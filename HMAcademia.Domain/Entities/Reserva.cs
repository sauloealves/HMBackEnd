using HMAcademia.Domain.Enums;

namespace HMAcademia.Domain.Entities;

public class Reserva
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public DateTime Data { get; set; }
    public TimeSpan HorarioInicio { get; set; }
    public TimeSpan HorarioFim { get; set; }
    public Guid QuadraId { get; set; }
    public Quadra? Quadra { get; set; }
    public Guid AlunoId { get; set; }
    public Aluno? Aluno { get; set; }
    
    public StatusReserva Status { get; set; } = StatusReserva.Confirmada;
    public string QrCode { get; set; } = string.Empty;
}
