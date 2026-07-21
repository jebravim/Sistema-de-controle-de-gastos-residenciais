import { useCallback, useEffect, useState } from "react";
import { listarPessoas } from "./api/client";
import { PessoasPanel } from "./components/PessoasPanel";
import { TransacoesPanel } from "./components/TransacoesPanel";
import { TotaisPanel } from "./components/TotaisPanel";
import type { Pessoa } from "./types";
import "./styles.css";

/**
 * Componente raiz da aplicação: mantém a lista de pessoas (compartilhada
 * pelo formulário de transações) e um contador "versao" que é incrementado
 * a cada alteração (criação de pessoa/transação, exclusão de pessoa) para
 * forçar os painéis de Transações e Totais a recarregar seus dados a partir
 * da API, mantendo tudo sincronizado sem precisar de uma biblioteca externa
 * de gerenciamento de estado.
 */
export default function App() {
  const [pessoas, setPessoas] = useState<Pessoa[]>([]);
  const [versao, setVersao] = useState(0);

  const carregarPessoas = useCallback(async () => {
    const dados = await listarPessoas();
    setPessoas(dados);
  }, []);

  useEffect(() => {
    carregarPessoas();
  }, [carregarPessoas, versao]);

  function handleAlteracao() {
    setVersao((v) => v + 1);
  }

  return (
    <div className="app">
      <header>
        <h1>Controle de Gastos Residenciais</h1>
      </header>

      <main className="grade">
        <PessoasPanel onAlteracao={handleAlteracao} />
        <TransacoesPanel pessoas={pessoas} versaoPessoas={versao} onAlteracao={handleAlteracao} />
        <TotaisPanel versao={versao} />
      </main>
    </div>
  );
}
