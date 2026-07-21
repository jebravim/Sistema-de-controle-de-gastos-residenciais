import { FormEvent, useEffect, useState } from "react";
import { criarPessoa, deletarPessoa, listarPessoas } from "../api/client";
import type { Pessoa } from "../types";

interface PessoasPanelProps {
  /** Notifica o componente pai (App) para recarregar transações/totais quando pessoas mudam. */
  onAlteracao: () => void;
}

/**
 * Painel de cadastro de pessoas: formulário de criação + listagem com
 * botão de exclusão. Ao excluir uma pessoa, o back-end remove em cascata
 * todas as transações dela, então avisamos o componente pai para atualizar
 * a lista de transações e os totais exibidos.
 */
export function PessoasPanel({ onAlteracao }: PessoasPanelProps) {
  const [pessoas, setPessoas] = useState<Pessoa[]>([]);
  const [nome, setNome] = useState("");
  const [idade, setIdade] = useState("");
  const [carregando, setCarregando] = useState(false);
  const [erro, setErro] = useState<string | null>(null);

  async function carregarPessoas() {
    try {
      const dados = await listarPessoas();
      setPessoas(dados);
    } catch (err) {
      setErro(err instanceof Error ? err.message : "Erro ao carregar pessoas.");
    }
  }

  useEffect(() => {
    carregarPessoas();
  }, []);

  async function handleSubmit(e: FormEvent) {
    e.preventDefault();
    setErro(null);

    if (!nome.trim() || idade === "") {
      setErro("Preencha nome e idade.");
      return;
    }

    setCarregando(true);
    try {
      await criarPessoa({ nome: nome.trim(), idade: Number(idade) });
      setNome("");
      setIdade("");
      await carregarPessoas();
      onAlteracao();
    } catch (err) {
      setErro(err instanceof Error ? err.message : "Erro ao criar pessoa.");
    } finally {
      setCarregando(false);
    }
  }

  async function handleDeletar(id: string, nomePessoa: string) {
    const confirmar = window.confirm(
      `Excluir "${nomePessoa}"? Todas as transações dessa pessoa também serão apagadas.`
    );
    if (!confirmar) return;

    try {
      await deletarPessoa(id);
      await carregarPessoas();
      onAlteracao();
    } catch (err) {
      setErro(err instanceof Error ? err.message : "Erro ao excluir pessoa.");
    }
  }

  return (
    <section className="painel">
      <h2>Pessoas</h2>

      <form onSubmit={handleSubmit} className="formulario">
        <div className="campo">
          <label htmlFor="nome">Nome</label>
          <input
            id="nome"
            type="text"
            value={nome}
            onChange={(e) => setNome(e.target.value)}
            placeholder="Ex: Maria Silva"
          />
        </div>

        <div className="campo campo-pequeno">
          <label htmlFor="idade">Idade</label>
          <input
            id="idade"
            type="number"
            min={0}
            max={130}
            value={idade}
            onChange={(e) => setIdade(e.target.value)}
            placeholder="Ex: 30"
          />
        </div>

        <button type="submit" disabled={carregando}>
          {carregando ? "Salvando..." : "Adicionar pessoa"}
        </button>
      </form>

      {erro && <p className="mensagem-erro">{erro}</p>}

      <ul className="lista">
        {pessoas.length === 0 && <li className="lista-vazia">Nenhuma pessoa cadastrada.</li>}
        {pessoas.map((pessoa) => (
          <li key={pessoa.id} className="item-lista">
            <span>
              <strong>{pessoa.nome}</strong> — {pessoa.idade} anos
              {pessoa.ehMenorDeIdade && <span className="etiqueta">menor de idade</span>}
            </span>
            <button className="botao-excluir" onClick={() => handleDeletar(pessoa.id, pessoa.nome)}>
              Excluir
            </button>
          </li>
        ))}
      </ul>
    </section>
  );
}
