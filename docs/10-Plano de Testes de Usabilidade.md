# 10 – Plano de Testes de Usabilidade

## Introdução

O teste de usabilidade é uma etapa fundamental no ciclo de desenvolvimento do sistema **Ibarber**. Ele consiste em uma avaliação prática da interface do usuário, observando pessoas reais enquanto interagem com a aplicação para executar tarefas específicas. O objetivo principal não é encontrar bugs no código, mas sim identificar problemas de design, barreiras de navegação e pontos de fricção que possam frustrar ou confundir o usuário.

Este plano descreve a metodologia, os participantes, as tarefas e as métricas que serão utilizadas para conduzir os testes de usabilidade, garantindo que o produto final seja não apenas funcional, mas também intuitivo, eficiente e agradável de usar.

---

## 1. Objetivos do Teste

O objetivo geral é avaliar a qualidade da experiência do usuário (UX) na interface do sistema **Ibarber**. Os objetivos específicos são:

-   **Verificar a Eficácia:** Determinar se os usuários dos dois perfis (**cliente** e **barbearia**) conseguem completar tarefas essenciais com sucesso e sem assistência.
-   **Medir a Eficiência:** Avaliar o tempo e o esforço necessários para que os usuários concluam essas tarefas, identificando fluxos que possam ser otimizados.
-   **Avaliar a Satisfação:** Medir o nível de satisfação subjetiva dos usuários ao interagir com a interface, utilizando métricas padronizadas.
-   **Identificar Problemas:** Localizar e documentar problemas específicos de usabilidade, como botões confusos, fluxos de navegação ilógicos ou falta de feedback do sistema.
-   **Coletar Feedback Qualitativo:** Reunir sugestões e comentários diretos dos usuários para guiar futuras melhorias no design.

---

## 2. Metodologia e Abordagem

### 2.1. Perfil dos Participantes
Serão recrutados de **5 a 8 usuários** para cada um dos três perfis, totalizando entre 15 e 24 sessões de teste. A seleção buscará participantes com diferentes níveis de familiaridade com tecnologia.

-   **Cliente:** Usuários que costumam agendar serviços online (não necessariamente de barbearia). Incluirá tanto jovens acostumados com aplicativos quanto pessoas com menos experiência digital.
-   **Barbeiro (Profissional):** Profissionais da área que possam ou não usar sistemas de agenda digital atualmente. O foco é avaliar se a transição ou o uso da ferramenta é natural para eles.
-   **Administrador:** Pessoas com perfil de gerenciamento de pequenos negócios, que seriam responsáveis por cadastrar serviços, profissionais e analisar resultados.

### 2.2. Procedimento do Teste
Cada sessão será individual, moderada e terá duração aproximada de 30 minutos, seguindo o roteiro:

1.  **Introdução (5 min):** O moderador apresenta o objetivo do teste (avaliar o sistema, não o usuário), explica o protocolo "pense em voz alta" e solicita o consentimento para a gravação da tela e do áudio.
2.  **Execução das Tarefas (15-20 min):** O participante recebe um cenário e executa as tarefas propostas enquanto verbaliza seus pensamentos. O moderador observa e faz anotações, intervindo o mínimo possível.
3.  **Questionário Pós-Teste (5 min):** O participante preenche o questionário SUS (System Usability Scale).
4.  **Debriefing (5 min):** Uma conversa final para coletar impressões gerais, críticas e sugestões.

### 2.3. Cenários e Tarefas
As tarefas propostas simulam o uso real do sistema:

-   **Cenário do Cliente:** "Imagine que você precisa cortar o cabelo esta semana. Use o sistema para encontrar um horário com seu barbeiro preferido, agendar o serviço de 'Corte Masculino' e, depois, imagine que surgiu um imprevisto e você precisa cancelar este agendamento."
-   **Cenário do Barbeiro:** "Você acabou de finalizar o atendimento de um cliente. Acesse sua agenda e marque o serviço como 'concluído' para liberar o horário seguinte."
-   **Cenário do Administrador:** "É o final do mês e você precisa verificar o desempenho da barbearia. Utilize o sistema para gerar um relatório que mostre o faturamento total de agosto de 2025."

---

## 3. Ferramentas e Instrumentos de Coleta

Para garantir a consistência e a qualidade dos dados coletados, os seguintes instrumentos serão utilizados:

-   **Roteiro de Tarefas:** Um documento padronizado para o moderador, garantindo que todos os participantes recebam as mesmas instruções.
-   **System Usability Scale (SUS):** Um questionário padrão da indústria com 10 perguntas para gerar uma pontuação quantitativa da percepção de usabilidade.
-   **Software de Gravação de Tela:** Ferramentas como Loom ou OBS Studio para gravar a tela e o áudio, permitindo uma análise posterior detalhada das sessões.
-   **Formulário de Anotações do Moderador:** Um template para registrar observações importantes, como tempo de tarefa, erros, hesitações e citações diretas dos participantes.

---

## 4. Métricas e Critérios de Sucesso

A usabilidade do sistema será considerada aprovada se as seguintes metas forem atingidas:

### 4.1. Métricas Quantitativas
-   **Taxa de Sucesso na Tarefa:** Pelo menos **80%** dos participantes devem conseguir completar as tarefas propostas sem erros críticos ou ajuda do moderador.
-   **Pontuação SUS:** A pontuação média do System Usability Scale deve ser igual ou superior a **70**, o que indica uma usabilidade "boa" na escala padrão.

### 4.2. Métricas Qualitativas
-   **Feedback Subjetivo:** Análise dos comentários e sugestões para identificar padrões e pontos de melhoria recorrentes.
-   **Lista de Problemas:** Ao final de todos os testes, será compilada uma lista de problemas de usabilidade, priorizada por severidade (crítico, alto, médio, baixo), que servirá como um backlog de melhorias para a equipe de desenvolvimento.

---

## 5. Cronograma Proposto

-   **Semana 1:** Recrutamento dos participantes e finalização dos roteiros de teste.
-   **Semana 2:** Execução das sessões de teste de usabilidade com todos os perfis.
-   **Semana 3:** Análise dos dados coletados, tabulação dos resultados e elaboração do relatório final com os achados e recomendações.
