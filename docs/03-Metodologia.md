# Metodologia
<span style="color:red">Pré-requisitos: <a href="02-Especificação do Projeto.md"> Documentação de Especificação</a></span>

Este documento detalha a metodologia de gerenciamento e desenvolvimento adotada pela equipe no projeto **Ibarber**. A escolha dos processos e ferramentas visa garantir organização, produtividade e a entrega de um produto de alta qualidade.

## 1. Visão Geral

O projeto **Ibarber** tem como objetivo principal desenvolver um sistema de agendamento para barbearias, permitindo que clientes visualizem a agenda dos barbeiros, marquem horários, cancelem agendamentos e gerenciem seus compromissos de forma simples e eficiente.

Para alcançar esse objetivo, a equipe adotou uma abordagem híbrida que combina a estrutura de planejamento do **Scrum** com a gestão de fluxo visual do **Kanban**. Essa metodologia, muitas vezes chamada de **Scrumban**, nos permite manter a agilidade para nos adaptarmos a mudanças enquanto mantemos um fluxo de trabalho claro e contínuo.

## 2. Abordagem Metodológica: Scrumban

O **Scrum** foi escolhido como a estrutura base por facilitar entregas de valor contínuas e pela clara definição de papéis, o que torna a equipe mais focada e produtiva. O **Kanban** complementa o Scrum ao fornecer um quadro visual para a gestão das tarefas do dia a dia, otimizando o fluxo de desenvolvimento e identificando gargalos rapidamente.

Dessa forma, a combinação das duas metodologias se mostrou a opção ideal para garantir o sucesso do projeto.

## 3. Papéis da Equipe

As responsabilidades no projeto foram distribuídas da seguinte forma:

-   **Product Owner (PO):** Raphael Yankous Machado Clemente
    -   *Responsável por definir as funcionalidades, gerenciar o backlog do produto e priorizar as tarefas para maximizar o valor entregue.*
-   **Scrum Master (SM):** Julio de Oliveira Nascimento
    -   *Responsável por facilitar o processo, remover impedimentos e garantir que a equipe siga as práticas ágeis definidas.*

-   **Equipe de Desenvolvimento e Design:**
    -   André Ferreira Bernardes
    -   Julio de Oliveira Nascimento
    -   Kelven Rodrigues da Silva
    -   Letícia de Lima Batista
    -   Mariana Rodrigues de Oliveira Amorim
    -   Raphael Yankous Machado Clemente

## 4. Ferramentas Utilizadas

| Categoria                 | Ferramenta(s)                                   | Finalidade                                                                 |
| ------------------------- | ----------------------------------------------- | -------------------------------------------------------------------------- |
| **Comunicação** | Microsoft Teams, Discord, WhatsApp              | Reuniões, comunicação síncrona e assíncrona, e alinhamentos rápidos.       |
| **Gestão de Tarefas** | GitHub Projects (Quadro Kanban)                 | Gerenciamento visual do fluxo de trabalho e acompanhamento das atividades. |
| **Desenvolvimento (IDE)** | Visual Studio Code                              | Editor de código-fonte para desenvolvimento front-end e back-end.          |
| **Controle de Versão** | Git & GitHub                                    | Versionamento do código-fonte, colaboração e gerenciamento de Pull Requests. |
| **Tecnologias Front-end** | HTML, CSS, JavaScript                           | Construção da interface do usuário e da experiência do cliente.             |
| **Tecnologias Back-end** | C#, MySQL                                       | Desenvolvimento da lógica de negócio, API e gerenciamento do banco de dados. |

## 5. Processo de Desenvolvimento

#### 5.1. Quadro Kanban

Para visualizar e gerenciar o fluxo de trabalho, a equipe utilizou um quadro Kanban no GitHub Projects, dividido nas seguintes colunas:

-   `Backlog:` Lista de todas as tarefas e funcionalidades planejadas para o projeto.
-   `To Do:` Tarefas priorizadas pela PO que estão prontas para serem iniciadas na sprint atual.
-   `In Progress:` Tarefas que estão sendo desenvolvidas ativamente por um membro da equipe.
-   `Review/Testing:` Tarefas finalizadas que aguardam revisão de código (Pull Request) ou validação funcional.
-   `Done:` Tarefas concluídas, revisadas e integradas ao projeto principal.

#### 5.2. Cerimônias Ágeis

Embora o fluxo seja contínuo como no Kanban, realizamos cerimônias inspiradas no Scrum para manter o alinhamento:

-   **Reuniões de Planejamento (Planning):** Realizadas no início de cada ciclo de duas semanas para priorizar as tarefas do `Backlog` e movê-las para `To Do`.
-   **Reuniões Diárias (Dailies):** Encontros rápidos para sincronizar o trabalho da equipe, discutir o que foi feito, o que será feito e identificar possíveis impedimentos.

## 6. Controle de Versão com Git e GitHub

Adotamos um fluxo de trabalho estruturado para garantir a organização e a qualidade do código-fonte.

#### 6.1. Estratégia de Branches (Ramificação)

Nosso modelo de ramificação foi simples e eficaz, baseado no GitFlow:

-   **`main`**: Esta branch contém apenas o código em produção, representando as versões estáveis e entregues do projeto.

#### 6.2. Processo de Pull Request (PR)

1.  Ao concluir uma tarefa em uma branch de `feature`, o desenvolvedor abria um **Pull Request** para a branch `develop`.
2.  O PR devia ser revisado por, no mínimo, **três outros membros da equipe**.
3.  Os revisores analisavam o código em busca de erros, melhorias e conformidade com os padrões do projeto.
4.  Após a aprovação, o PR era mesclado (merged) na branch `develop`.

## 7. Qualidade e Testes

A garantia de qualidade foi um pilar do nosso processo de desenvolvimento.

-   **Testes Manuais:** Ao final do desenvolvimento de cada funcionalidade, foram realizados testes manuais para validar os requisitos. Isso incluía a verificação de fluxos de usuário, como o processo de cadastro, login e agendamento, para garantir que tudo funcionava conforme o esperado.
-   **Revisão de Código (Code Review):** O processo de Pull Request serviu como nossa principal ferramenta para garantir a qualidade interna do código. A revisão por pares ajudou a identificar bugs e a manter um código mais limpo e padronizado.
