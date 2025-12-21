# ADR-005: Consolidação via Worker

## Status
Aceito

## Contexto
O consolidado diário não deve impactar a escrita de transações.

## Decisão
Criar um Worker Service separado para processar consolidação.

## Consequências
- Desacoplamento total
- Escala independente
- Processamento assíncrono

## Alternativas
- Processar na própria API
(Rejeitado por acoplamento)
