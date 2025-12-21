# Arquitetura

## Visão Geral
O sistema CashFlow foi desenvolvido para controlar lançamentos financeiros (débito e crédito) e gerar o saldo diário consolidado. A solução é composta por dois serviços principais:

- **Transactions API**: responsável pelo registro e consulta de transações.
- **DailySummary (API + Worker)**: responsável por consolidar o saldo diário a partir dos eventos gerados.

## Padrões e Arquitetura
- **Clean Architecture**: separação em camadas (Domain, Application, Infrastructure, API).
- **DDD (Domain-Driven Design)**: entidades, value objects e eventos de domínio.
- **CQRS**: comandos para escrita e queries para leitura.
- **Outbox Pattern**: garante consistência entre gravação da transação e publicação de eventos.
- **SOLID**: aplicado em serviços, handlers e abstrações.
- **MediatR**: orquestra comandos e queries.
- **EF Core**: ORM para persistência (SQLite/PostgreSQL).
- **Background Worker**: processamento assíncrono de eventos.

## Componentes
- **Domain**: regras de negócio (Transaction, Money, TransactionCategory).
- **Application**: comandos, queries, DTOs e validações.
- **Infrastructure**: EF Core, repositórios, Outbox, integrações.
- **API**: controllers e configuração.
- **Worker**: consumo do Outbox e atualização do saldo diário.

## Persistência
- Banco SQLite para ambiente local.
- Tabelas principais: transactions, outbox_messages, daily_balances, daily_balance_entries.

## Comunicação
- Eventos de domínio são serializados no Outbox.
- Worker consome eventos e atualiza projeções de leitura (DailySummary).

## Observações
A arquitetura foi pensada para facilitar evolução para mensageria real (RabbitMQ/Kafka) e múltiplos bancos no futuro.
