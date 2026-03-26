using HMAcademia.Application.DTOs;

namespace HMAcademia.Application.Interfaces;

public interface IAuthService
{
    Task<AuthResponseDto> LoginAsync(LoginRequestDto request);
    Task<AuthResponseDto> RegisterAsync(RegisterAlunoDto request);
}

public interface IReservaService
{
    Task<IEnumerable<ReservaDto>> GetReservasByDateAsync(DateTime data);
    Task<IEnumerable<ReservaDto>> GetMyReservasAsync(Guid alunoId);
    Task<ReservaDto> CreateReservaAsync(CreateReservaDto request, Guid alunoId);
    Task CancelReservaAsync(Guid reservaId, Guid alunoId);
}

public interface IQuadraService
{
    Task<IEnumerable<QuadraDto>> GetAllAsync();
}
