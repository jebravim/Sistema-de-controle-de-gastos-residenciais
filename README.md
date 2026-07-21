# Controle de Gastos Residenciais

Sistema full-stack para controle de gastos residenciais, composto por:

- **Back-end**: ASP.NET Core Web API (.NET 8) + Entity Framework Core + SQLite
- **Front-end**: React + TypeScript (Vite)

## Estrutura do projeto

```
gastos-residenciais/
├── backend/
│   └── GastosResidenciais.Api/
│       ├── Controllers/       # Endpoints da API (Pessoas, Transacoes, Totais)
│       ├── Models/             # Entidades do domínio (Pessoa, Transacao, TipoTransacao)
│       ├── DTOs/               # Contratos de entrada/saída da API
│       ├── Data/                # AppDbContext (mapeamento EF Core)
│       └── Program.cs          # Configuração e inicialização da aplicação
└── frontend/
    └── src/
        ├── api/client.ts       # Chamadas HTTP para a API
        ├── components/          # PessoasPanel, TransacoesPanel, TotaisPanel
        ├── types/                # Tipos TypeScript espelhando os DTOs do back-end
        └── App.tsx              # Componente raiz que orquestra os painéis
```

## Regras de negócio implementadas

1. **Pessoas**: criação, listagem e exclusão. Ao excluir uma pessoa, todas as
   suas transações são apagadas automaticamente (exclusão em cascata configurada
   no `AppDbContext`, `OnDelete(DeleteBehavior.Cascade)`).
2. **Transações**: criação e listagem (sem edição/exclusão, por especificação).
   - A `PessoaId` informada precisa existir previamente no cadastro de pessoas.
   - Se a pessoa for **menor de 18 anos**, apenas transações do tipo **Despesa**
     podem ser cadastradas para ela (bloqueado tanto na API quanto reforçado na UI).
3. **Totais**: para cada pessoa, exibe total de receitas, despesas e saldo
   (receitas − despesas); ao final, exibe o total geral de todas as pessoas.

## Persistência

Os dados são armazenados em um arquivo SQLite (`gastos.db`), criado automaticamente
na primeira execução do back-end na pasta `backend/GastosResidenciais.Api/`.
Como é um arquivo em disco, os dados **persistem entre reinícios da aplicação**.

## Como executar

### Pré-requisitos
- .NET SDK 8.0+
- Node.js 18+ e npm

### 1) Back-end (API)

```bash
cd backend/GastosResidenciais.Api
dotnet restore
dotnet run
```

A API sobe em `http://localhost:5100` (configurado em `Properties/launchSettings.json`)
e o Swagger fica disponível em `http://localhost:5100/swagger` para testar os
endpoints manualmente.

### 2) Front-end

Em outro terminal:

```bash
cd frontend
npm install
npm run dev
```

O front-end sobe em `http://localhost:5173` e já está configurado para consumir
a API em `http://localhost:5100` (ver `frontend/src/api/client.ts`).

> Observação: como este projeto foi desenvolvido em um ambiente sandbox sem
> acesso à internet e sem o SDK do .NET instalado, o código não pôde ser
> compilado/testado automaticamente aqui. Ele foi escrito com atenção a
> sintaxe e tipos, mas recomenda-se rodar `dotnet build` e `npm run build`
> localmente antes de considerar o projeto pronto para uso.

## Endpoints da API

| Método | Rota                | Descrição                                  |
|--------|----------------------|---------------------------------------------|
| GET    | `/api/pessoas`       | Lista todas as pessoas                       |
| POST   | `/api/pessoas`       | Cria uma pessoa (`{ nome, idade }`)          |
| DELETE | `/api/pessoas/{id}`  | Remove uma pessoa (e suas transações)        |
| GET    | `/api/transacoes`    | Lista todas as transações                    |
| POST   | `/api/transacoes`    | Cria uma transação (`{ descricao, valor, tipo, pessoaId }`) |
| GET    | `/api/totais`        | Consulta de totais por pessoa + total geral  |
