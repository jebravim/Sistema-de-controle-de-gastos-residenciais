namespace GastosResidenciais.Api.DTOs;

/// <summary>
/// Totais consolidados (receitas, despesas e saldo) de uma única pessoa.
/// </summary>
public class TotalPorPessoaDto
{
    public Guid PessoaId { get; set; }
    public string PessoaNome { get; set; } = string.Empty;
    public int Idade { get; set; }
    public decimal TotalReceitas { get; set; }
    public decimal TotalDespesas { get; set; }

    /// <summary>Saldo = TotalReceitas - TotalDespesas.</summary>
    public decimal Saldo { get; set; }
}

/// <summary>
/// Resposta completa da consulta de totais: o detalhamento por pessoa
/// seguido do total geral consolidado de todas as pessoas.
/// </summary>
public class ConsultaTotaisDto
{
    public List<TotalPorPessoaDto> Pessoas { get; set; } = new();

    public decimal TotalGeralReceitas { get; set; }
    public decimal TotalGeralDespesas { get; set; }
    public decimal SaldoGeral { get; set; }
}
