# Sistema de Controle de Gastos Residenciais

Este projeto foi desenvolvido como parte de um desafio técnico. É um sistema
full-stack para controle de gastos residenciais, com cadastro de pessoas,
cadastro de transações (receitas e despesas) e consulta de totais.

Sou estudante do 6º semestre de Ciência da Computação e usei esse desafio
para praticar tanto back-end em .NET quanto front-end em React com
TypeScript, integrando os dois do zero.

## Tecnologias utilizadas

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

## Como pensei a solução

Optei por separar bem as responsabilidades: o back-end concentra toda a
regra de negócio (validações, cálculo de totais, cascata de exclusão) e o
front-end fica só responsável por exibir os dados e enviar as requisições —
assim, mesmo que no futuro eu troque o front por outra tecnologia, a lógica
principal continua protegida na API.

## Regras de negócio implementadas

1. **Pessoas**: criação, listagem e exclusão. Ao excluir uma pessoa, todas
   as suas transações são apagadas automaticamente (configurei exclusão em
   cascata no `AppDbContext`, com `OnDelete(DeleteBehavior.Cascade)`).
2. **Transações**: criação e listagem (sem edição/exclusão, conforme pedido
   no desafio).
   - A `PessoaId` informada precisa existir previamente no cadastro de pessoas.
   - Se a pessoa for **menor de 18 anos**, só é permitido cadastrar
     transações do tipo **Despesa** para ela (bloqueei isso tanto na API
     quanto reforcei na interface, mas a validação que realmente vale é a
     da API).
3. **Totais**: para cada pessoa, mostro o total de receitas, despesas e o
   saldo (receitas − despesas); no final, mostro o total geral somando
   todas as pessoas.

## Persistência

Os dados ficam salvos em um arquivo SQLite (`gastos.db`), criado
automaticamente na primeira vez que a API roda, dentro da pasta
`backend/GastosResidenciais.Api/`. Como é um arquivo em disco, os dados
continuam lá mesmo depois de fechar e abrir a aplicação de novo.

## Como rodar o projeto

### Pré-requisitos
- .NET SDK 8.0+
- Node.js 18+ e npm

### 1) Back-end (API)

```bash
cd backend/GastosResidenciais.Api
dotnet restore
dotnet run
```

A API sobe em `http://localhost:5100`. Deixei o Swagger habilitado em
`http://localhost:5100/swagger` para dar para testar os endpoints direto,
sem precisar do front.

### 2) Front-end

Em outro terminal:

```bash
cd frontend
npm install
npm run dev
```

O front sobe em `http://localhost:5173` e já está configurado para
conversar com a API em `http://localhost:5100` (ver `frontend/src/api/client.ts`).

## Endpoints da API

| Método | Rota                | Descrição                                  |
|--------|----------------------|---------------------------------------------|
| GET    | `/api/pessoas`       | Lista todas as pessoas                       |
| POST   | `/api/pessoas`       | Cria uma pessoa (`{ nome, idade }`)          |
| DELETE | `/api/pessoas/{id}`  | Remove uma pessoa (e suas transações)        |
| GET    | `/api/transacoes`    | Lista todas as transações                    |
| POST   | `/api/transacoes`    | Cria uma transação (`{ descricao, valor, tipo, pessoaId }`) |
| GET    | `/api/totais`        | Consulta de totais por pessoa + total geral  |

## Possíveis melhorias futuras

Algumas ideias que ficaram de fora por causa do escopo do desafio, mas que
eu gostaria de evoluir:

- Autenticação/autorização (hoje qualquer um pode acessar os endpoints)
- Testes automatizados (unitários para as regras de negócio e de integração
  para os endpoints)
- Paginação na listagem de transações
- Edição de transações com histórico de alterações
