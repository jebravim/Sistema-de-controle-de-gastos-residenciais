using GastosResidenciais.Api.Data;
using GastosResidenciais.Api.DTOs;
using GastosResidenciais.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GastosResidenciais.Api.Controllers;

/// <summary>
/// Endpoints de gerenciamento de pessoas: criação, deleção e listagem.
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class PessoasController : ControllerBase
{
    private readonly AppDbContext _context;

    public PessoasController(AppDbContext context)
    {
        _context = context;
    }

    /// <summary>Lista todas as pessoas cadastradas, ordenadas por nome.</summary>
    [HttpGet]
    public async Task<ActionResult<IEnumerable<PessoaDto>>> Listar()
    {
        var pessoas = await _context.Pessoas
            .OrderBy(p => p.Nome)
            .Select(p => new PessoaDto
            {
                Id = p.Id,
                Nome = p.Nome,
                Idade = p.Idade,
                EhMenorDeIdade = p.Idade < 18
            })
            .ToListAsync();

        return Ok(pessoas);
    }

    /// <summary>Cria uma nova pessoa. O Id é gerado automaticamente pelo servidor.</summary>
    [HttpPost]
    public async Task<ActionResult<PessoaDto>> Criar([FromBody] CriarPessoaDto dto)
    {
        var pessoa = new Pessoa
        {
            Nome = dto.Nome.Trim(),
            Idade = dto.Idade
        };

        _context.Pessoas.Add(pessoa);
        await _context.SaveChangesAsync();

        var resultado = new PessoaDto
        {
            Id = pessoa.Id,
            Nome = pessoa.Nome,
            Idade = pessoa.Idade,
            EhMenorDeIdade = pessoa.EhMenorDeIdade
        };

        return CreatedAtAction(nameof(Listar), new { id = pessoa.Id }, resultado);
    }

    /// <summary>
    /// Remove uma pessoa pelo Id. Graças à configuração de exclusão em cascata
    /// no AppDbContext (OnDelete: Cascade), o próprio banco de dados apaga
    /// automaticamente todas as transações associadas a essa pessoa.
    /// </summary>
    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Deletar(Guid id)
    {
        var pessoa = await _context.Pessoas.FindAsync(id);
        if (pessoa is null)
        {
            return NotFound(new { mensagem = "Pessoa não encontrada." });
        }

        _context.Pessoas.Remove(pessoa);
        await _context.SaveChangesAsync(); // dispara a exclusão em cascata das transações

        return NoContent();
    }
}
