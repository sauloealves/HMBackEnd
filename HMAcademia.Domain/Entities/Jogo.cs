namespace HMAcademia.Domain.Entities;

public class Jogo
{
    public Guid Id { get; set; } = Guid.NewGuid();
    
    public Guid Aluno1Id { get; set; }
    public Aluno? Aluno1 { get; set; }
    
    public Guid Aluno2Id { get; set; }
    public Aluno? Aluno2 { get; set; }
    
    public string Resultado { get; set; } = string.Empty; // ex: 6-4, 6-2
    public DateTime Data { get; set; } = DateTime.UtcNow;
    
    public Guid? TorneioId { get; set; }
    public Torneio? Torneio { get; set; }
}
