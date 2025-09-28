## Backlogs
<span style="color:red">Pré-requisitos: <a href="02-Especificação do Projeto.md"> Documentação de Especificação</a></span>

Este documento detalha a metodologia de gerenciamento e desenvolvimento adotada pela equipe no projeto **Ibarber**. A escolha dos processos e ferramentas visa garantir organização, produtividade e a entrega de um produto de alta qualidade.

# Backlog do Projeto – Sistema de Agendamento para Barbearias

Este documento descreve o backlog do produto, organizado em épicos e histórias de usuário, além de um plano de Sprints sugerido para o desenvolvimento do sistema.

---

## Épico 1: Autenticação e Perfis de Usuário

-   **História 1.1:** Como **cliente**, quero me cadastrar com e-mail/telefone, para poder acessar o sistema.
-   **História 1.2:** Como **profissional**, quero fazer login, para acessar minha agenda.
-   **História 1.3:** Como **administrador**, quero me autenticar, para acessar o painel de controle.
-   **História 1.4:** Como **usuário**, quero recuperar minha senha, para voltar a acessar o sistema.

## Épico 2: Agendamento de Serviços

-   **História 2.1:** Como **cliente**, quero visualizar a lista de serviços, para escolher o que desejo.
-   **História 2.2:** Como **cliente**, quero selecionar um barbeiro disponível, para ser atendido no horário escolhido.
-   **História 2.3:** Como **cliente**, quero agendar um serviço em um dia e horário disponíveis, para garantir meu atendimento.
-   **História 2.4:** Como **cliente**, quero cancelar ou reagendar meu horário, caso seja necessário.
-   **História 2.5:** Como **profissional**, quero visualizar meus agendamentos do dia, para organizar meu trabalho.

## Épico 3: Gestão Administrativa

-   **História 3.1:** Como **administrador**, quero cadastrar barbeiros, para que possam ser selecionados nos agendamentos.
-   **História 3.2:** Como **administrador**, quero gerenciar os serviços oferecidos, para atualizar preços e descrições.
-   **História 3.3:** Como **administrador**, quero gerar relatórios de atendimentos, para acompanhar o desempenho da barbearia.
-   **História 3.4:** Como **administrador**, quero visualizar indicadores (cancelamentos, serviços mais agendados), para apoiar decisões estratégicas.

## Épico 4: Notificações e Comunicação

-   **História 4.1:** Como **cliente**, quero receber uma confirmação de agendamento, para garantir que meu horário está reservado.
-   **História 4.2:** Como **cliente**, quero receber lembretes automáticos antes do horário, para não esquecer do meu atendimento.
-   **História 4.3:** Como **profissional**, quero ser notificado sobre novos agendamentos, para estar preparado.

## Épico 5: Histórico e Usabilidade

-   **História 5.1:** Como **cliente**, quero visualizar meu histórico de atendimentos, para saber quando foi meu último corte/barba.
-   **História 5.2:** Como **profissional**, quero ver estatísticas de atendimentos realizados, para acompanhar meu desempenho.
-   **História 5.3:** Como **administrador**, quero exportar relatórios em PDF/Excel, para análises externas.

---

## Plano de Sprints

### Sprint 1 (Duração: 2 semanas)
-   Configuração do ambiente de desenvolvimento e do repositório.
-   Desenvolvimento da autenticação básica (cadastro e login de clientes).
-   Criação da estrutura inicial do banco de dados.
-   Criação dos protótipos das telas de login e cadastro.

### Sprint 2 (Duração: 2 semanas)
-   Implementação do fluxo de agendamento de serviços pelo cliente.
-   Desenvolvimento da visualização da agenda (para clientes e profissionais).
-   Criação do protótipo da tela de agendamento.

### Sprint 3 (Duração: 2 semanas)
-   Desenvolvimento do módulo administrativo (cadastro de barbeiros e serviços).
-   Implementação de relatórios simples (quantidade de agendamentos).
-   Criação de notificações básicas (confirmação de agendamento por e-mail).

### Sprint 4 (Duração: 2 semanas)
-   Implementação das funcionalidades de cancelamento e reagendamento.
-   Desenvolvimento de relatórios avançados (taxa de cancelamentos, faturamento).
-   Criação de notificações automáticas (lembretes de horário).

### Sprint 5 (Duração: 2 semanas)
-   Realização de ajustes de usabilidade com base em feedback.
-   Desenvolvimento das telas de histórico do cliente e do profissional.
-   Implementação da funcionalidade de exportação de relatórios (PDF/Excel).
-   Execução dos testes finais e preparação do projeto para a entrega.

---
