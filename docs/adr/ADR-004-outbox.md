# ADR-004: Uso do Outbox Pattern

## Status
Aceito

## Contexto
Necessidade de comunicação assíncrona confiável entre serviços.

## Decisão
Implementar Outbox Pattern:
- Persistir eventos no mesmo commit
- Processar via worker

## Consequências
- Garantia de consistência
- Processamento idempotente
- Mais tabelas e lógica

## Alternativas
- Publicar direto em fila
(Rejeitado por risco de inconsistência)
