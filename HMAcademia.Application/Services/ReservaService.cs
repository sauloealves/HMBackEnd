using HMAcademia.Application.DTOs;
using HMAcademia.Application.Interfaces;
using HMAcademia.Domain.Entities;
using HMAcademia.Domain.Enums;
using HMAcademia.Domain.Interfaces;

namespace HMAcademia.Application.Services;

public class ReservaService : IReservaService
{
    private readonly IUnitOfWork _uow;

    public ReservaService(IUnitOfWork uow)
    {
        _uow = uow;
    }

    public async Task<IEnumerable<ReservaDto>> GetReservasByDateAsync(DateTime data)
    {
        var reservas = await _uow.Reservas.GetByDateAsync(data.Date);
        return reservas.Select(MapToDto);
    }

    public async Task<IEnumerable<ReservaDto>> GetMyReservasAsync(Guid alunoId)
    {
        var reservas = await _uow.Reservas.GetByAlunoIdAsync(alunoId);
        return reservas.Select(MapToDto);
    }

    public async Task<ReservaDto> CreateReservaAsync(CreateReservaDto request, Guid alunoId)
    {
        if (request.HorarioInicio >= request.HorarioFim)
            throw new Exception("Horário inválido.");

        var hasConflict = await _uow.Reservas.HasConflictAsync(request.QuadraId, request.Data.Date, request.HorarioInicio, request.HorarioFim);
        if (hasConflict)
            throw new Exception("Este horário já está reservado para esta quadra.");

        var reserva = new Reserva
        {
            Data = request.Data.Date,
            HorarioInicio = request.HorarioInicio,
            HorarioFim = request.HorarioFim,
            QuadraId = request.QuadraId,
            AlunoId = alunoId,
            Status = StatusReserva.Confirmada,
            QrCode = $"HM-REC-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid().ToString().Substring(0, 8)}"
        };

        await _uow.Reservas.AddAsync(reserva);
        await _uow.CommitAsync();

        // Load the quadra detail
        reserva.Quadra = await _uow.Quadras.GetByIdAsync(request.QuadraId);

        return MapToDto(reserva);
    }

    public async Task CancelReservaAsync(Guid reservaId, Guid alunoId)
    {
        var reserva = await _uow.Reservas.GetByIdAsync(reservaId);
        if (reserva == null) throw new Exception("Reserva não encontrada.");
        if (reserva.AlunoId != alunoId) throw new Exception("Não autorizado para cancelar esta reserva.");
        
        reserva.Status = StatusReserva.Cancelada;
        await _uow.Reservas.UpdateAsync(reserva);
        await _uow.CommitAsync();
    }

    private ReservaDto MapToDto(Reserva r)
    {
        return new ReservaDto
        {
            Id = r.Id,
            Data = r.Data,
            HorarioInicio = r.HorarioInicio,
            HorarioFim = r.HorarioFim,
            QuadraId = r.QuadraId,
            AlunoId = r.AlunoId,
            Status = r.Status,
            QrCode = r.QrCode,
            Quadra = r.Quadra == null ? null : new QuadraDto
            {
                Id = r.Quadra.Id,
                Nome = r.Quadra.Nome,
                Tipo = r.Quadra.Tipo,
                ImagemUrl = r.Quadra.ImagemUrl,
                Status = r.Quadra.Status
            }
        };
    }
}
