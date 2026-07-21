using System.ComponentModel.DataAnnotations;

namespace GastosResidenciais.Api.DTOs;

/// <summary>
/// Dados recebidos do cliente para criação de uma pessoa.
/// Não inclui Id (gerado pelo servidor) nem lista de transações.
/// </summary>
public class CriarPessoaDto
{
    [Required(ErrorMessage = "O nome é obrigatório.")]
    [MaxLength(200)]
    public string Nome { get; set; } = string.Empty;

    [Range(0, 130, ErrorMessage = "Idade inválida.")]
    public int Idade { get; set; }
}

/// <summary>
/// Dados de uma pessoa retornados pela API (usado na listagem simples).
/// </summary>
public class PessoaDto
{
    public Guid Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public int Idade { get; set; }
    public bool EhMenorDeIdade { get; set; }
}
