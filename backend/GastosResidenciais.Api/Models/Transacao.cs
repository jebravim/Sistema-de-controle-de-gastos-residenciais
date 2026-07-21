namespace GastosResidenciais.Api.Models;

/// <summary>
/// Entidade que representa uma transação financeira (receita ou despesa)
/// associada a uma pessoa cadastrada.
/// </summary>
public class Transacao
{
    /// <summary>Identificador único, gerado automaticamente (GUID).</summary>
    public Guid Id { get; set; } = Guid.NewGuid();

    public string Descricao { get; set; } = string.Empty;

    /// <summary>
    /// Valor monetário da transação. Sempre armazenado como valor positivo;
    /// o sinal (soma ou subtração no saldo) é determinado pelo campo Tipo,
    /// nunca pelo sinal do próprio número. Isso evita ambiguidade/erros de
    /// cadastro (ex: usuário digitar valor negativo por engano).
    /// </summary>
    public decimal Valor { get; set; }

    public TipoTransacao Tipo { get; set; }

    /// <summary>Data/hora (UTC) de criação da transação, definida automaticamente pelo servidor.</summary>
    public DateTime DataCriacao { get; set; } = DateTime.UtcNow;

    /// <summary>Chave estrangeira para a pessoa dona da transação.</summary>
    public Guid PessoaId { get; set; }

    /// <summary>Propriedade de navegação para a pessoa dona da transação.</summary>
    public Pessoa? Pessoa { get; set; }
}
