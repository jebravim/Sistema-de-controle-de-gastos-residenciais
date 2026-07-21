import { useEffect, useState } from "react";
import { consultarTotais } from "../api/client";
import type { ConsultaTotais } from "../types";

interface TotaisPanelProps {
  /** Incrementado sempre que uma pessoa ou transação é criada/removida, força recarregar os totais. */
  versao: number;
}

const formatoMoeda = new Intl.NumberFormat("pt-BR", { style: "currency", currency: "BRL" });

/**
 * Painel de consulta de totais: lista cada pessoa com seu total de receitas,
 * despesas e saldo, seguido do total geral consolidado de todas as pessoas.
 * Os cálculos em si são feitos pelo back-end (TotaisController); este
 * componente apenas exibe o resultado já pronto.
 */
export function TotaisPanel({ versao }: TotaisPanelProps) {
  const [totais, setTotais] = useState<ConsultaTotais | null>(null);
  const [erro, setErro] = useState<string | null>(null);

  useEffect(() => {
    consultarTotais()
      .then(setTotais)
      .catch((err) => setErro(err instanceof Error ? err.message : "Erro ao carregar totais."));
  }, [versao]);

  if (erro) return <p className="mensagem-erro">{erro}</p>;
  if (!totais) return <p>Carregando totais...</p>;

  return (
    <section className="painel">
      <h2>Totais</h2>

      <table className="tabela-totais">
        <thead>
          <tr>
            <th>Pessoa</th>
            <th>Receitas</th>
            <th>Despesas</th>
            <th>Saldo</th>
          </tr>
        </thead>
        <tbody>
          {totais.pessoas.length === 0 && (
            <tr>
              <td colSpan={4} className="lista-vazia">
                Nenhuma pessoa cadastrada.
              </td>
            </tr>
          )}
          {totais.pessoas.map((p) => (
            <tr key={p.pessoaId}>
              <td>
                {p.pessoaNome}
                <br />
                <span className="id-cadastro">ID: {p.pessoaId}</span>
              </td>
              <td className="valor-positivo">{formatoMoeda.format(p.totalReceitas)}</td>
              <td className="valor-negativo">{formatoMoeda.format(p.totalDespesas)}</td>
              <td className={p.saldo >= 0 ? "valor-positivo" : "valor-negativo"}>
                {formatoMoeda.format(p.saldo)}
              </td>
            </tr>
          ))}
        </tbody>
        <tfoot>
          <tr>
            <td>
              <strong>Total geral</strong>
            </td>
            <td className="valor-positivo">
              <strong>{formatoMoeda.format(totais.totalGeralReceitas)}</strong>
            </td>
            <td className="valor-negativo">
              <strong>{formatoMoeda.format(totais.totalGeralDespesas)}</strong>
            </td>
            <td className={totais.saldoGeral >= 0 ? "valor-positivo" : "valor-negativo"}>
              <strong>{formatoMoeda.format(totais.saldoGeral)}</strong>
            </td>
          </tr>
        </tfoot>
      </table>
    </section>
  );
}
