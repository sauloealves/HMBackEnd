using HMAcademia.Domain.Enums;

namespace HMAcademia.Application.DTOs;

public class QuadraDto
{
    public Guid Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public TipoQuadra Tipo { get; set; }
    public string ImagemUrl { get; set; } = string.Empty;
    public StatusQuadra Status { get; set; }
}

public class ReservaDto
{
    public Guid Id { get; set; }
    public DateTime Data { get; set; }
    public TimeSpan HorarioInicio { get; set; }
    public TimeSpan HorarioFim { get; set; }
    public Guid QuadraId { get; set; }
    public Guid AlunoId { get; set; }
    public StatusReserva Status { get; set; }
    public string QrCode { get; set; } = string.Empty;
    public QuadraDto? Quadra { get; set; }
}

public class CreateReservaDto
{
    public DateTime Data { get; set; }
    public TimeSpan HorarioInicio { get; set; }
    public TimeSpan HorarioFim { get; set; }
    public Guid QuadraId { get; set; }
}
