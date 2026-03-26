using HMAcademia.Application.DTOs;
using HMAcademia.Application.Interfaces;
using HMAcademia.Domain.Entities;
using HMAcademia.Domain.Interfaces;

namespace HMAcademia.Application.Services;

public interface ITokenService
{
    string GenerateToken(Aluno aluno);
}

public class AuthService : IAuthService
{
    private readonly IUnitOfWork _uow;
    private readonly ITokenService _tokenService;

    public AuthService(IUnitOfWork uow, ITokenService tokenService)
    {
        _uow = uow;
        _tokenService = tokenService;
    }

    public async Task<AuthResponseDto> LoginAsync(LoginRequestDto request)
    {
        var aluno = await _uow.Alunos.GetByEmailAsync(request.Email);
        if (aluno == null || !VerifyPassword(request.Senha, aluno.SenhaHash))
            throw new Exception("Email ou senha inválidos.");

        return new AuthResponseDto
        {
            Token = _tokenService.GenerateToken(aluno),
            Aluno = MapToDto(aluno)
        };
    }

    public async Task<AuthResponseDto> RegisterAsync(RegisterAlunoDto request)
    {
        var existing = await _uow.Alunos.GetByEmailAsync(request.Email);
        if (existing != null)
            throw new Exception("Email já cadastrado.");

        var aluno = new Aluno
        {
            Nome = request.Nome,
            Email = request.Email,
            Idade = request.Idade,
            Categoria = request.Categoria,
            SenhaHash = HashPassword(request.Senha)
        };

        await _uow.Alunos.AddAsync(aluno);
        await _uow.CommitAsync();

        return new AuthResponseDto
        {
            Token = _tokenService.GenerateToken(aluno),
            Aluno = MapToDto(aluno)
        };
    }

    private string HashPassword(string password)
    {
        // Simple mock for demonstration (use BCrypt in production)
        return Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes(password));
    }

    private bool VerifyPassword(string password, string hash)
    {
        return HashPassword(password) == hash;
    }

    private AlunoDto MapToDto(Aluno aluno)
    {
        return new AlunoDto
        {
            Id = aluno.Id,
            Nome = aluno.Nome,
            Email = aluno.Email,
            Idade = aluno.Idade,
            Categoria = aluno.Categoria,
            Perfil = aluno.Perfil,
            FotoUrl = aluno.FotoUrl,
            Vitorias = aluno.Vitorias,
            Derrotas = aluno.Derrotas,
            Desempenho = aluno.Vitorias + aluno.Derrotas == 0 ? 0 : (decimal)aluno.Vitorias / (aluno.Vitorias + aluno.Derrotas) * 100
        };
    }
}
