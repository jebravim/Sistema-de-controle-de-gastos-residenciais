using System.ComponentModel.DataAnnotations;
using GastosResidenciais.Api.Models;

namespace GastosResidenciais.Api.DTOs;

/// <summary>
/// Dados recebidos do cliente para criação de uma transação.
/// </summary>
public class CriarTransacaoDto
{
    [Required(ErrorMessage = "A descrição é obrigatória.")]
    [MaxLength(300)]
    public string Descricao { get; set; } = string.Empty;

    [Range(0.01, double.MaxValue, ErrorMessage = "O valor deve ser maior que zero.")]
    public decimal Valor { get; set; }

    [Required]
    public TipoTransacao Tipo { get; set; }

    /// <summary>Identificador da pessoa dona da transação. Precisa existir previamente no cadastro de pessoas.</summary>
    [Required(ErrorMessage = "A pessoa é obrigatória.")]
    public Guid PessoaId { get; set; }
}

/// <summary>
/// Dados de uma transação retornados pela API, já incluindo o nome da pessoa
/// para facilitar a exibição no front-end sem precisar de outra consulta.
/// </summary>
public class TransacaoDto
{
    public Guid Id { get; set; }
    public string Descricao { get; set; } = string.Empty;
    public decimal Valor { get; set; }
    public TipoTransacao Tipo { get; set; }
    public DateTime DataCriacao { get; set; }
    public Guid PessoaId { get; set; }
    public string PessoaNome { get; set; } = string.Empty;
}
