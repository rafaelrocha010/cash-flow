# Runbook

## Pré-requisitos
- .NET 8 SDK
- SQLite
- Docker (opcional)

## Subir localmente
1. Abrir a solution (.sln) dentro da pasta da API de Transactions.
2. Definir múltiplos projetos de inicialização:
   - CashFlow.Transactions.Api
   - CashFlow.DailySummary.Worker
   - CashFlow.DailySummary.Api
3. Executar.

## Fluxo de validação
1. POST /api/transactions
2. Verificar tabelas outbox_messages e transactions.
3. Aguardar worker processar.
4. Consultar saldo no DailySummary.

## Troubleshooting
- Erro SQLite: verificar caminho do arquivo.
- Tabelas ausentes: recriar banco.
- Worker não processa: verificar logs.

## Logs
Usar console do Visual Studio para acompanhar.
