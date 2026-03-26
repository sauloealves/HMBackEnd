using HMAcademia.Domain.Enums;

namespace HMAcademia.Domain.Entities;

public class Aluno
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Nome { get; set; } = string.Empty;
    public int Idade { get; set; }
    public CategoriaAluno Categoria { get; set; }
    public string FotoUrl { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string SenhaHash { get; set; } = string.Empty;
    public PerfilUsuario Perfil { get; set; } = PerfilUsuario.Aluno;
    
    public int Vitorias { get; set; }
    public int Derrotas { get; set; }
    public DateTime DataCadastro { get; set; } = DateTime.UtcNow;

    // Relacionamentos
    public ICollection<Reserva> Reservas { get; set; } = new List<Reserva>();
    public ICollection<Jogo> JogosComoAluno1 { get; set; } = new List<Jogo>();
    public ICollection<Jogo> JogosComoAluno2 { get; set; } = new List<Jogo>();
}
