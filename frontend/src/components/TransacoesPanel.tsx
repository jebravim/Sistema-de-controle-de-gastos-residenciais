import { FormEvent, useEffect, useState } from "react";
import { criarTransacao, listarTransacoes } from "../api/client";
import type { Pessoa, TipoTransacao, Transacao } from "../types";

interface TransacoesPanelProps {
  pessoas: Pessoa[];
  /** Incrementado pelo componente pai sempre que pessoas mudam, força recarregar a lista. */
  versaoPessoas: number;
  onAlteracao: () => void;
}

const formatoMoeda = new Intl.NumberFormat("pt-BR", { style: "currency", currency: "BRL" });

/**
 * Painel de cadastro de transações: formulário de criação + listagem.
 * Não há edição nem exclusão, conforme especificação. A validação de que
 * "menor de idade só pode ter despesas" é reforçada aqui na UI (desabilitando
 * a opção "Receita" quando a pessoa selecionada é menor), mas a validação
 * definitiva acontece sempre no back-end (TransacoesController).
 */
export function TransacoesPanel({ pessoas, versaoPessoas, onAlteracao }: TransacoesPanelProps) {
  const [transacoes, setTransacoes] = useState<Transacao[]>([]);
  const [descricao, setDescricao] = useState("");
  const [valor, setValor] = useState("");
  const [tipo, setTipo] = useState<TipoTransacao>("Despesa");
  const [pessoaId, setPessoaId] = useState("");
  const [carregando, setCarregando] = useState(false);
  const [erro, setErro] = useState<string | null>(null);

  async function carregarTransacoes() {
    try {
      const dados = await listarTransacoes();
      setTransacoes(dados);
    } catch (err) {
      setErro(err instanceof Error ? err.message : "Erro ao carregar transações.");
    }
  }

  useEffect(() => {
    carregarTransacoes();
  }, [versaoPessoas]);

  const pessoaSelecionada = pessoas.find((p) => p.id === pessoaId);

  // Se a pessoa escolhida for menor de idade e "Receita" estiver selecionado,
  // força de volta para "Despesa" — mesma regra aplicada no servidor.
  useEffect(() => {
    if (pessoaSelecionada?.ehMenorDeIdade && tipo === "Receita") {
      setTipo("Despesa");
    }
  }, [pessoaSelecionada, tipo]);

  async function handleSubmit(e: FormEvent) {
    e.preventDefault();
    setErro(null);

    if (!descricao.trim() || !valor || !pessoaId) {
      setErro("Preencha descrição, valor e pessoa.");
      return;
    }

    setCarregando(true);
    try {
      await criarTransacao({
        descricao: descricao.trim(),
        valor: Number(valor),
        tipo,
        pessoaId,
      });
      setDescricao("");
      setValor("");
      await carregarTransacoes();
      onAlteracao();
    } catch (err) {
      setErro(err instanceof Error ? err.message : "Erro ao criar transação.");
    } finally {
      setCarregando(false);
    }
  }

  return (
    <section className="painel">
      <h2>Transações</h2>

      <form onSubmit={handleSubmit} className="formulario">
        <div className="campo">
          <label htmlFor="pessoa">Pessoa</label>
          <select id="pessoa" value={pessoaId} onChange={(e) => setPessoaId(e.target.value)}>
            <option value="">Selecione...</option>
            {pessoas.map((p) => (
              <option key={p.id} value={p.id}>
                {p.nome} {p.ehMenorDeIdade ? "(menor de idade)" : ""}
              </option>
            ))}
          </select>
        </div>

        <div className="campo">
          <label htmlFor="descricao">Descrição</label>
          <input
            id="descricao"
            type="text"
            value={descricao}
            onChange={(e) => setDescricao(e.target.value)}
            placeholder="Ex: Supermercado"
          />
        </div>

        <div className="campo campo-pequeno">
          <label htmlFor="valor">Valor (R$)</label>
          <input
            id="valor"
            type="number"
            min={0.01}
            step={0.01}
            value={valor}
            onChange={(e) => setValor(e.target.value)}
            placeholder="0,00"
          />
        </div>

        <div className="campo campo-pequeno">
          <label htmlFor="tipo">Tipo</label>
          <select id="tipo" value={tipo} onChange={(e) => setTipo(e.target.value as TipoTransacao)}>
            <option value="Despesa">Despesa</option>
            <option value="Receita" disabled={pessoaSelecionada?.ehMenorDeIdade}>
              Receita
            </option>
          </select>
        </div>

        <button type="submit" disabled={carregando}>
          {carregando ? "Salvando..." : "Adicionar transação"}
        </button>
      </form>

      {pessoaSelecionada?.ehMenorDeIdade && (
        <p className="mensagem-aviso">
          {pessoaSelecionada.nome} é menor de idade: apenas despesas podem ser cadastradas.
        </p>
      )}
      {erro && <p className="mensagem-erro">{erro}</p>}

      <ul className="lista">
        {transacoes.length === 0 && <li className="lista-vazia">Nenhuma transação cadastrada.</li>}
        {transacoes.map((t) => (
          <li key={t.id} className="item-lista">
            <span>
              <strong>{t.descricao}</strong> — {t.pessoaNome}
              <span className={t.tipo === "Receita" ? "etiqueta etiqueta-receita" : "etiqueta etiqueta-despesa"}>
                {t.tipo}
              </span>
            </span>
            <span>{formatoMoeda.format(t.valor)}</span>
          </li>
        ))}
      </ul>
    </section>
  );
}
