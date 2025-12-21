# ADR-003: Adoção de CQRS

## Status
Aceito

## Contexto
Leitura e escrita possuem características e escalabilidade distintas.

## Decisão
Separar comandos e consultas:
- Escrita via Commands
- Leitura via Queries e Read Models

## Consequências
- Leitura otimizada
- Maior clareza de responsabilidades
- Mais classes e código

## Alternativas
- CRUD direto no repositório
