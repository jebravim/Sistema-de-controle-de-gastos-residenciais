import type {
  ConsultaTotais,
  ErroApi,
  NovaPessoa,
  NovaTransacao,
  Pessoa,
  Transacao,
} from "../types";

// URL base da API back-end (.NET). Ajuste aqui se a porta configurada em
// launchSettings.json for alterada.
const API_BASE_URL = "http://localhost:5100/api";

/**
 * Extrai uma mensagem de erro amigável a partir da resposta de erro da API,
 * suportando tanto o formato { mensagem } (erros de regra de negócio)
 * quanto o formato { errors: {...} } (erros de validação automática do ASP.NET).
 */
async function extrairMensagemErro(response: Response): Promise<string> {
  try {
    const corpo: ErroApi = await response.json();
    if (corpo.mensagem) return corpo.mensagem;
    if (corpo.errors) {
      return Object.values(corpo.errors).flat().join(" ");
    }
  } catch {
    // resposta sem corpo JSON; cai no fallback abaixo
  }
  return `Erro inesperado (HTTP ${response.status}).`;
}

async function tratarResposta<T>(response: Response): Promise<T> {
  if (!response.ok) {
    throw new Error(await extrairMensagemErro(response));
  }
  // Respostas 204 No Content não têm corpo para parsear.
  if (response.status === 204) {
    return undefined as T;
  }
  return (await response.json()) as T;
}

// ---- Pessoas ---------------------------------------------------------------

export async function listarPessoas(): Promise<Pessoa[]> {
  const response = await fetch(`${API_BASE_URL}/pessoas`);
  return tratarResposta<Pessoa[]>(response);
}

export async function criarPessoa(dados: NovaPessoa): Promise<Pessoa> {
  const response = await fetch(`${API_BASE_URL}/pessoas`, {
    method: "POST",
    headers: { "Content-Type": "application/json" },
    body: JSON.stringify(dados),
  });
  return tratarResposta<Pessoa>(response);
}

export async function deletarPessoa(id: string): Promise<void> {
  const response = await fetch(`${API_BASE_URL}/pessoas/${id}`, {
    method: "DELETE",
  });
  return tratarResposta<void>(response);
}

// ---- Transações -------------------------------------------------------------

export async function listarTransacoes(): Promise<Transacao[]> {
  const response = await fetch(`${API_BASE_URL}/transacoes`);
  return tratarResposta<Transacao[]>(response);
}

export async function criarTransacao(dados: NovaTransacao): Promise<Transacao> {
  const response = await fetch(`${API_BASE_URL}/transacoes`, {
    method: "POST",
    headers: { "Content-Type": "application/json" },
    body: JSON.stringify(dados),
  });
  return tratarResposta<Transacao>(response);
}

// ---- Totais ------------------------------------------------------------

export async function consultarTotais(): Promise<ConsultaTotais> {
  const response = await fetch(`${API_BASE_URL}/totais`);
  return tratarResposta<ConsultaTotais>(response);
}
