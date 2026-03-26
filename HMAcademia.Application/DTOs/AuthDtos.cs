using HMAcademia.Domain.Enums;

namespace HMAcademia.Application.DTOs;

public class LoginRequestDto
{
    public string Email { get; set; } = string.Empty;
    public string Senha { get; set; } = string.Empty;
}

public class AuthResponseDto
{
    public string Token { get; set; } = string.Empty;
    public AlunoDto Aluno { get; set; } = null!;
}

public class AlunoDto
{
    public Guid Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public int Idade { get; set; }
    public CategoriaAluno Categoria { get; set; }
    public string FotoUrl { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public PerfilUsuario Perfil { get; set; }
    public int Vitorias { get; set; }
    public int Derrotas { get; set; }
    public decimal Desempenho { get; set; }
}

public class RegisterAlunoDto
{
    public string Nome { get; set; } = string.Empty;
    public int Idade { get; set; }
    public CategoriaAluno Categoria { get; set; }
    public string Email { get; set; } = string.Empty;
    public string Senha { get; set; } = string.Empty;
}
