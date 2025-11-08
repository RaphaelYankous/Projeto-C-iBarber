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

## 4. Escopo dos Testes (Exemplos de Cenários)

-   **Autenticação:**
    -   Login com credenciais válidas.
    -   Login com credenciais inválidas (senha ou e-mail incorretos).
    -   Processo de recuperação de senha.
-   **Agendamento:**
    -   Criar um novo agendamento em um horário disponível.
    -   Impedir a criação de agendamento em horário já ocupado (duplicidade).
    -   Realizar o reagendamento de um serviço.
    -   Cancelar um agendamento.
-   **Agenda do Barbeiro:**
    -   Verificar se a agenda reflete os novos agendamentos em tempo real.
    -   Garantir que horários cancelados voltem a ficar disponíveis.
-   **Relatórios:**
    -   Verificar a integridade e a precisão dos dados exportados nos relatórios.
      
     **Notificações:**
    - Enviar notificações automaticas via email.
    - Enviar notificações automaticas via WhatsApp e SMS.

## 5. Critérios de Aprovação

-   100% dos testes unitários das funções críticas devem passar.
-   Os cenários E2E principais (fluxos do MVP) devem passar em todas as execuções.
-   Erros críticos (que impedem o uso da funcionalidade) devem ser resolvidos antes do merge para a branch `main`.
