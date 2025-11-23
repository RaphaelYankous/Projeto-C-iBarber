# 10 – Plano de Testes de Usabilidade

> <span style="color:red">Pré-requisitos: [Protótipo Interativo ou Versão Estável do Sistema]</span>

## Introdução

O teste de usabilidade é uma etapa fundamental no ciclo de desenvolvimento do sistema **iBarber**. Ele consiste em uma avaliação prática da interface do usuário, observando pessoas reais enquanto interagem com a aplicação para executar tarefas específicas. O objetivo principal não é encontrar "bugs" no código, mas sim identificar problemas de design, barreiras de navegação e pontos de fricção que possam frustrar ou confundir o usuário.

Este plano descreve a metodologia, os participantes, as tarefas e as métricas que serão utilizadas para conduzir os testes, garantindo que o produto final seja intuitivo, eficiente e agradável de usar.

---

## 1. Objetivos do Teste

O objetivo geral é avaliar a qualidade da experiência do usuário (UX) na interface do sistema **iBarber**. Os objetivos específicos são:

- **Verificar a Eficácia:** Determinar se os usuários conseguem completar fluxos críticos (agendar, cadastrar profissional, consultar agenda) sem erros.
- **Medir a Eficiência:** Avaliar o tempo necessário para concluir tarefas chave, como o agendamento de um serviço.
- **Avaliar a Satisfação:** Medir a percepção subjetiva do usuário quanto à facilidade de uso e estética.
- **Validar Novas Funcionalidades:** Testar especificamente se a lógica de "Horários Disponíveis" e "Restrição de Acesso (Admin vs Profissional)" está clara para o usuário final.
- **Identificar Problemas:** Documentar gargalos de navegação e terminologias confusas.

---

## 2. Metodologia e Abordagem

### 2.1. Perfil dos Participantes
Serão recrutados **3 a 5 usuários** para cada perfil, totalizando entre 9 e 15 sessões. A literatura de usabilidade (Nielsen) indica que 5 usuários são suficientes para descobrir 85% dos problemas de usabilidade.

| Perfil | Descrição | Quantidade |
| :--- | :--- | :---: |
| **Cliente** | Pessoas que utilizam serviços de barbearia e têm familiaridade básica com tecnologia (uso de smartphone/web). | 5 |
| **Profissional** | Barbeiros ou cabeleireiros que precisam consultar sua agenda diária. | 3 |
| **Administrador** | Gerentes ou donos de barbearia responsáveis pelo cadastro de funcionários e serviços. | 3 |

### 2.2. Procedimento do Teste
As sessões serão individuais, moderadas (presencialmente ou via Teams/Google Meet) e seguirão o protocolo **"Think Aloud"** (Pensar em Voz Alta).

1.  **Boas-vindas (5 min):** Explicação de que "estamos testando o sistema, não você". Solicitação de permissão para gravação.
2.  **Execução das Tarefas (20 min):** O usuário recebe um cenário e tenta realizá-lo no sistema.
3.  **Questionário Pós-Teste (5 min):** Aplicação do SUS (System Usability Scale).
4.  **Debriefing:** Perguntas abertas sobre a experiência.

### 2.3. Cenários de Tarefa (Scripts)

Os cenários foram desenhados para cobrir as funcionalidades principais já implementadas:

#### 🧑 Cenário A: Cliente (Foco: Agendamento e Edição)
> "Você precisa cortar o cabelo na próxima **Terça-feira**. Acesse o sistema, cadastre-se e agende um horário com o barbeiro **João**. Após agendar, imagine que você teve um imprevisto: entre nos seus agendamentos e altere o horário para mais tarde. Por fim, verifique se recebeu a confirmação no seu e-mail."

#### 💈 Cenário B: Profissional (Foco: Visualização de Agenda)
> "Você é o barbeiro **João**. Faça login no sistema e verifique quais clientes você tem para atender hoje. Tente ver a agenda de outro barbeiro para garantir que você só tem acesso aos seus dados."

#### 🛠️ Cenário C: Administrador (Foco: Gestão e Horários)
> "Você contratou um novo barbeiro chamado **Pedro**. Cadastre-o no sistema, definindo que ele trabalha apenas de **Terça a Quinta**, das 13h às 19h. Em seguida, cadastre um novo serviço chamado 'Barboterapia' com o valor de R$ 45,00."

---

## 3. Ferramentas e Métricas

### 3.1. Ferramentas
- **Ambiente de Teste:** Versão de Homologação do iBarber (Azure) ou Localhost estável.
- **Captura:** OBS Studio ou gravação do Teams (Tela + Áudio).
- **Formulário:** Google Forms para o questionário SUS.

### 3.2. Métricas de Sucesso
A usabilidade será considerada aprovada se atingir os seguintes critérios:

* **Taxa de Sucesso:** 80% dos usuários completam a tarefa sem ajuda crítica.
* **Erros Críticos:** Máximo de 1 erro impeditivo (que trava o usuário) por cenário.
* **Score SUS:** Média acima de **68** (considerada a média global de usabilidade).

---

## 4. Roteiro de Perguntas (Debriefing)

Ao final da tarefa, o moderador fará as seguintes perguntas:
1.  *O que você achou mais difícil de fazer?*
2.  *Houve algum momento em que você não sabia onde clicar?*
3.  *As informações de horário disponível ficaram claras para você?*
4.  *Se você pudesse mudar uma coisa no sistema, o que seria?*

---

## 5. Cronograma

| Atividade | Período | Responsável |
| :--- | :--- | :--- |
| Planejamento e Recrutamento | Semana 1 | Equipe de Projeto |
| Execução dos Testes (Sessões) | Semana 2 | Moderador |
| Análise e Relatório de Melhorias | Semana 3 | Equipe de Dev/Design |
