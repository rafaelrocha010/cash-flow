# CashFlow - Controle de Fluxo de Caixa

## 📌 Visão Geral

Este projeto foi desenvolvido como solução para o **teste técnico de controle de fluxo de caixa diário de um comerciante**, onde é necessário:

- Registrar lançamentos de **débito e crédito**;
- Manter o **saldo diário consolidado**;
- Expor os dados por meio de APIs;
- Garantir boa arquitetura, organização e qualidade de código.

A solução foi construída em .NET 8 utilizando **Clean Architecture**, **DDD**, **CQRS**, **Outbox Pattern** e princípios **SOLID**, com dois principais serviços:

- **Transactions** → responsável pelos lançamentos financeiros;
- **DailySummary** → responsável por consolidar e expor o saldo diário.

---

## 🎯 Requisitos do Desafio e Como Foram Atendidos

### ✅ Registrar Débitos e Créditos
Implementado no serviço **Transactions API**, com endpoint para criação de transações que aceita:
- Data
- Valor
- Moeda
- Tipo (Débito/Crédito)
- Categoria
- Descrição

Persistência feita com **EF Core + SQLite**.

### ✅ Controlar Fluxo de Caixa Diário
Cada transação registrada gera um **Domain Event** (`TransactionRecordedDomainEvent`), persistido via **Outbox Pattern**.

### ✅ Consolidar Saldo Diário
O serviço **DailySummary Worker** consome a tabela de outbox e atualiza:
- `daily_balances`
- `daily_balance_entries`

Garantindo:
- Idempotência
- Consistência eventual
- Processamento assíncrono

### ✅ Expor Saldo Consolidado
Implementado também um **DailySummary API**, que consulta as tabelas consolidadas e expõe endpoints para:

- Obter saldo por dia;
- Consultar histórico.

### ✅ Arquitetura e Boas Práticas
Foram utilizados:
- **SOLID**
- **Clean Architecture**
- **DDD tático**
- **CQRS**
- **Outbox Pattern**
- **Background Workers**
- **DTOs e Mappings**
- **Camadas bem definidas**

### ✅ Testes
Foram criados testes básicos para:
- Domínio (Value Objects e Entidades)
- Application Services

Foco em:
- Regras de negócio
- Criação de transações
- Operações de Money

---

## 🧱 Arquitetura

A solução segue **Clean Architecture**, com camadas:

- **Domain** → regras de negócio, entidades, value objects, eventos;
- **Application** → casos de uso, comandos, queries, handlers;
- **Infrastructure** → EF Core, SQLite, Outbox, repositórios;
- **API / Worker** → exposição HTTP e processamento em background.

Serviços:
- CashFlow.Transactions.Api
- CashFlow.DailySummary.Api
- CashFlow.DailySummary.Worker

Comunicação entre serviços:
- Banco compartilhado via **Outbox Pattern**.

---

## 🛠️ Tecnologias Utilizadas

- .NET 8
- ASP.NET Core Web API
- EF Core
- SQLite
- MediatR
- FluentValidation
- AutoMapper
- BackgroundService
- xUnit
- Docker (suporte)
- Swagger

---

## 📂 Estrutura do Repositório

```
/CashFlow.Transactions.Api
  ├── CashFlow.Transactions.Api
  ├── CashFlow.sln   <-- SOLUTION AQUI
  ├── CashFlow.Transactions.Application
  ├── CashFlow.Transactions.Domain
  ├── CashFlow.Transactions.Infrastructure
  ├── CashFlow.DailySummary.Application
  ├── CashFlow.DailySummary.Domain
  ├── CashFlow.DailySummary.Infrastructure
  ├── CashFlow.DailySummary.Api
  └── CashFlow.DailySummary.Worker
```

⚠️ A solution `.sln` está localizada **dentro da pasta `CashFlow.Transactions.Api`**.

---

## ▶️ Como Executar

### Pré-requisitos
- .NET SDK 8+
- SQLite
- Visual Studio 2022+ ou CLI

### 1️⃣ Abrir a solução
Abra o arquivo:

```
CashFlow.Transactions.Api/CashFlow.sln
```

### 2️⃣ Configurar múltiplos projetos de inicialização
No Visual Studio:
- Clique com botão direito na Solution → Properties;
- Configure para iniciar:
  - CashFlow.Transactions.Api
  - CashFlow.DailySummary.Api
  - CashFlow.DailySummary.Worker

### 3️⃣ Executar
Pressione **F5**.

As APIs estarão disponíveis com Swagger:

- Transactions → `/swagger`
- DailySummary → `/swagger`

### ⚠️ Banco de dados
O SQLite está configurado via `appsettings.json`.  
Atualmente usa caminho local, por exemplo:

```
Data Source=./data/cashflow.db
```

> Em outras máquinas, pode ser necessário ajustar o caminho para um diretório existente.

---

## 🔄 Fluxo Funcional

1. POST `/api/transactions` → registra transação;
2. Domain Event é gerado;
3. Interceptor grava na tabela `outbox_messages`;
4. Worker do DailySummary consome a outbox;
5. Atualiza `daily_balances` e `daily_balance_entries`;
6. DailySummary API expõe o saldo consolidado.

---

## 🧪 Testes

Os testes estão organizados por camada:
- Domain.Tests
- Application.Tests

Para rodar:
```
dotnet test
```

---

## 🐳 Docker

Estrutura preparada para execução via Docker.

Exemplo futuro:
```
docker compose up --build
```

(Ver pasta `/docker` para evolução.)

---

## 🚀 Pontos de Evolução

- Migrations automáticas;
- Health checks;
- Observabilidade (logs estruturados, métricas);
- Autenticação/Autorização;
- Mensageria real (RabbitMQ/Kafka);
- Cache;
- Paginação e filtros avançados;
- CI/CD;
- Testes de integração e contrato;
- Refino de APIs públicas.

---

## 📘 ADR e C4

Este projeto utiliza:
- **ADR (Architecture Decision Records)** para documentar decisões;
- **C4 Model** para diagramas de contexto, containers e componentes.

👉 Os arquivos estarão na pasta `/docs`.

---

## 👤 Autor

Desenvolvido por Rafael Rocha de Jesus como solução para o desafio técnico de controle de fluxo de caixa diário.

---
