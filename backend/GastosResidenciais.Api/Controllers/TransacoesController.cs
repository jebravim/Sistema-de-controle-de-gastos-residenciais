using GastosResidenciais.Api.Data;
using GastosResidenciais.Api.DTOs;
using GastosResidenciais.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GastosResidenciais.Api.Controllers;

/// <summary>
/// Endpoints de gerenciamento de transações: criação e listagem.
/// Conforme especificação, não há edição nem deleção de transações.
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class TransacoesController : ControllerBase
{
    private readonly AppDbContext _context;

    public TransacoesController(AppDbContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Lista todas as transações cadastradas, das mais recentes para as mais antigas,
    /// já incluindo o nome da pessoa correspondente.
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<IEnumerable<TransacaoDto>>> Listar()
    {
        var transacoes = await _context.Transacoes
            .Include(t => t.Pessoa)
            .OrderByDescending(t => t.DataCriacao)
            .Select(t => new TransacaoDto
            {
                Id = t.Id,
                Descricao = t.Descricao,
                Valor = t.Valor,
                Tipo = t.Tipo,
                DataCriacao = t.DataCriacao,
                PessoaId = t.PessoaId,
                PessoaNome = t.Pessoa!.Nome
            })
            .ToListAsync();

        return Ok(transacoes);
    }

    /// <summary>
    /// Cria uma nova transação, aplicando as seguintes validações de negócio:
    /// 1) A pessoa informada (PessoaId) precisa existir no cadastro de pessoas.
    /// 2) Se a pessoa for menor de idade (menos de 18 anos), somente transações
    ///    do tipo Despesa podem ser cadastradas para ela (receitas são bloqueadas).
    /// </summary>
    [HttpPost]
    public async Task<ActionResult<TransacaoDto>> Criar([FromBody] CriarTransacaoDto dto)
    {
        var pessoa = await _context.Pessoas.FindAsync(dto.PessoaId);
        if (pessoa is null)
        {
            // Regra: o identificador de pessoa informado precisa existir previamente.
            return BadRequest(new { mensagem = "A pessoa informada não existe no cadastro." });
        }

        if (pessoa.EhMenorDeIdade && dto.Tipo == TipoTransacao.Receita)
        {
            // Regra: menores de 18 anos só podem ter despesas cadastradas.
            return BadRequest(new
            {
                mensagem = $"{pessoa.Nome} é menor de idade ({pessoa.Idade} anos) e só pode ter despesas cadastradas, não receitas."
            });
        }

        var transacao = new Transacao
        {
            Descricao = dto.Descricao.Trim(),
            Valor = dto.Valor,
            Tipo = dto.Tipo,
            PessoaId = dto.PessoaId
        };

        _context.Transacoes.Add(transacao);
        await _context.SaveChangesAsync();

        var resultado = new TransacaoDto
        {
            Id = transacao.Id,
            Descricao = transacao.Descricao,
            Valor = transacao.Valor,
            Tipo = transacao.Tipo,
            DataCriacao = transacao.DataCriacao,
            PessoaId = transacao.PessoaId,
            PessoaNome = pessoa.Nome
        };

        return CreatedAtAction(nameof(Listar), new { id = transacao.Id }, resultado);
    }
}
