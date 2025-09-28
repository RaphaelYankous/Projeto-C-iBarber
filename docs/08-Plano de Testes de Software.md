# 08 – Plano de Testes de Software

## 1. Objetivo

Garantir que as funcionalidades entregues atuem conforme especificado e que regressões sejam evitadas durante novas implementações.

## 2. Tipos de Testes

-   **Unitários:** Testes focados na lógica isolada de componentes ou funções (ex: funções de agendamento, validações de formulário).
-   **Integração:** Testes que verificam a comunicação entre diferentes partes do sistema (ex: endpoints da API, comunicação cliente-servidor).
-   **End-to-end (E2E):** Testes que simulam o fluxo completo do usuário na aplicação (ex: login → agendamento → confirmação).
-   **Regressão:** Execução de uma suíte de testes automatizados após alterações críticas no código para garantir que funcionalidades existentes não foram quebradas.
-   **Performance (Básico):** Análise de endpoints críticos sob carga simulada para identificar gargalos.

## 3. Ferramentas Sugeridas

-   **Testes Unitários e de Integração:**
    -   **Front-end:** Navegador com console aberto.
