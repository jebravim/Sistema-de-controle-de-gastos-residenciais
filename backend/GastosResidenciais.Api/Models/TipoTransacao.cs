namespace GastosResidenciais.Api.Models;

/// <summary>
/// Representa o tipo de uma transação financeira.
/// Usado tanto para armazenamento (persistido como texto no banco, ver AppDbContext)
/// quanto para a regra de negócio que restringe menores de idade a apenas Despesas.
/// </summary>
public enum TipoTransacao
{
    Despesa = 0,
    Receita = 1
}
