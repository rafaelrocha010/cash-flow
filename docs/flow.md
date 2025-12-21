# Fluxo de Funcionamento

## 1. Registro de Transação
1. Cliente envia POST para Transactions API.
2. Controller chama Application Service.
3. Command Handler cria a entidade Transaction.
4. EF Core salva a transação.
5. Interceptor grava evento no Outbox na mesma transação.

## 2. Processamento Assíncrono
1. Worker do DailySummary consulta outbox_messages.
2. Para cada evento não consumido:
   - Marca consumo (outbox_consumption).
   - Busca a transação gravada.
   - Atualiza ou cria saldo diário.
   - Registra entrada em daily_balance_entries.

## 3. Consulta de Saldo
1. Cliente chama API do DailySummary.
2. API consulta daily_balances.
3. Retorna saldo consolidado do dia.

## Benefícios
- Escrita desacoplada da leitura.
- Processamento resiliente.
- Idempotência garantida.
