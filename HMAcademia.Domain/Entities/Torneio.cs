using HMAcademia.Domain.Enums;

namespace HMAcademia.Domain.Entities;

public class Torneio
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Nome { get; set; } = string.Empty;
    public CategoriaAluno Categoria { get; set; }
    public DateTime DataInicio { get; set; }
    public DateTime DataFim { get; set; }
    
    public ICollection<Jogo> Jogos { get; set; } = new List<Jogo>();
}
