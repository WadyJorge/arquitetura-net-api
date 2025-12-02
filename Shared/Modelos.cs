// Shared/Modelos.cs
namespace Shared
{
    // Representa a opção de voto (Ex: Candidato A, Candidato B)
    public class OpcaoVoto
    {
        public int Id { get; set; }
        public string Nome { get; set; } = string.Empty;
        public int QuantidadeVotos { get; set; }
    }

    // O que o front manda para o back quando alguém vota
    public class VotoRequest
    {
        public int OpcaoId { get; set; }
    }
}
