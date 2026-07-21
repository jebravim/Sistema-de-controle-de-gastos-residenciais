namespace GastosResidenciais.Api.Models;

/// <summary>
/// Entidade que representa uma pessoa do domínio de controle de gastos residenciais.
/// Cada pessoa pode ter várias transações associadas (relacionamento 1:N).
/// </summary>
public class Pessoa
{
    /// <summary>
    /// Identificador único, gerado automaticamente pelo banco de dados (GUID).
    /// Optou-se por Guid em vez de int autoincremental para evitar a necessidade
    /// de consultar o banco antes de referenciar o id em outras camadas (ex: front-end),
    /// e para que o identificador nunca seja reaproveitado após uma exclusão.
    /// </summary>
    public Guid Id { get; set; } = Guid.NewGuid();

    public string Nome { get; set; } = string.Empty;

    public int Idade { get; set; }

    /// <summary>
    /// Propriedade de navegação: todas as transações pertencentes a esta pessoa.
    /// Configurada em AppDbContext com exclusão em cascata (Cascade Delete):
    /// ao apagar a pessoa, todas as suas transações são apagadas automaticamente
    /// pelo próprio banco de dados, conforme exigido na especificação.
    /// </summary>
    public List<Transacao> Transacoes { get; set; } = new();

    /// <summary>
    /// Regra de negócio central do domínio: define se a pessoa é menor de idade.
    /// Usada pelo TransacaoService para impedir o cadastro de receitas para menores.
    /// </summary>
    public bool EhMenorDeIdade => Idade < 18;
}
