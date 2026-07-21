// Tipos compartilhados pelo front-end, espelhando os DTOs expostos pela API
// (GastosResidenciais.Api/DTOs). Mantê-los sincronizados com o back-end evita
// erros de digitação e dá autocomplete/checagem de tipos no restante do app.

/** Tipo de transação: precisa bater com o enum TipoTransacao do C#. */
export type TipoTransacao = "Despesa" | "Receita";

export interface Pessoa {
  id: string;
  nome: string;
  idade: number;
  ehMenorDeIdade: boolean;
}

export interface NovaPessoa {
  nome: string;
  idade: number;
}

export interface Transacao {
  id: string;
  descricao: string;
  valor: number;
  tipo: TipoTransacao;
  dataCriacao: string;
  pessoaId: string;
  pessoaNome: string;
}

export interface NovaTransacao {
  descricao: string;
  valor: number;
  tipo: TipoTransacao;
  pessoaId: string;
}

export interface TotalPorPessoa {
  pessoaId: string;
  pessoaNome: string;
  idade: number;
  totalReceitas: number;
  totalDespesas: number;
  saldo: number;
}

export interface ConsultaTotais {
  pessoas: TotalPorPessoa[];
  totalGeralReceitas: number;
  totalGeralDespesas: number;
  saldoGeral: number;
}

/** Formato padrão de erro retornado pela API (ver controllers, BadRequest(new { mensagem })). */
export interface ErroApi {
  mensagem?: string;
  errors?: Record<string, string[]>;
}
