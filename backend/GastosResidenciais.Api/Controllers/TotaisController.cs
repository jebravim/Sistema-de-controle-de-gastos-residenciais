using GastosResidenciais.Api.Data;
using GastosResidenciais.Api.DTOs;
using GastosResidenciais.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GastosResidenciais.Api.Controllers;

/// <summary>
/// Endpoint de consulta de totais: para cada pessoa cadastrada, exibe o total
/// de receitas, despesas e o saldo; ao final, exibe o total geral consolidado.
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class TotaisController : ControllerBase
{
    private readonly AppDbContext _context;

    public TotaisController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<ConsultaTotaisDto>> Consultar()
    {
        // Carrega todas as pessoas com suas transações em uma única consulta
        // (evita o problema de N+1 queries ao calcular os totais de cada uma).
        var pessoas = await _context.Pessoas
            .Include(p => p.Transacoes)
            .OrderBy(p => p.Nome)
            .ToListAsync();

        var totaisPorPessoa = pessoas.Select(p =>
        {
            var totalReceitas = p.Transacoes
                .Where(t => t.Tipo == TipoTransacao.Receita)
                .Sum(t => t.Valor);

            var totalDespesas = p.Transacoes
                .Where(t => t.Tipo == TipoTransacao.Despesa)
                .Sum(t => t.Valor);

            return new TotalPorPessoaDto
            {
                PessoaId = p.Id,
                PessoaNome = p.Nome,
                Idade = p.Idade,
                TotalReceitas = totalReceitas,
                TotalDespesas = totalDespesas,
                Saldo = totalReceitas - totalDespesas
            };
        }).ToList();

        // Total geral: soma simples dos totais individuais de cada pessoa.
        var resposta = new ConsultaTotaisDto
        {
            Pessoas = totaisPorPessoa,
            TotalGeralReceitas = totaisPorPessoa.Sum(t => t.TotalReceitas),
            TotalGeralDespesas = totaisPorPessoa.Sum(t => t.TotalDespesas),
            SaldoGeral = totaisPorPessoa.Sum(t => t.Saldo)
        };

        return Ok(resposta);
    }
}
