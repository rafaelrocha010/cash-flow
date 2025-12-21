```md
# ADR-001: Adoção da Clean Architecture

## Status
Aceito

## Contexto
O desafio exige uma arquitetura escalável, resiliente e bem organizada, com separação clara de responsabilidades.

## Decisão
Adotar Clean Architecture, separando o código em camadas:
- Domain
- Application
- Infrastructure
- API / Worker

## Consequências
Positivas:
- Baixo acoplamento
- Alta testabilidade
- Evolução facilitada

Negativas:
- Maior número de projetos
- Curva inicial de entendimento

## Alternativas Consideradas
- Arquitetura em camadas tradicional
- Monólito simples

Rejeitadas por menor flexibilidade.