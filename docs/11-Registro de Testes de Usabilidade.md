# 11 – Registro de Testes de Usabilidade

> <span style="color:red">Pré-requisitos: [10 – Plano de Testes de Usabilidade](10-Plano%20de%20Testes%20de%20Usabilidade.md)</span>

## Introdução

O registro de testes de usabilidade é o artefato onde são documentadas as evidências da avaliação prática do sistema **iBarber**. Este documento consolida os dados coletados durante a observação dos usuários (perfis de Cliente, Profissional e Administrador) ao executarem tarefas críticas na aplicação.

O objetivo é validar se as funcionalidades implementadas atendem aos critérios de eficácia, eficiência e satisfação definidos no planejamento, além de gerar um plano de ação para correções.

---

## 1. Perfil dos Participantes

Os testes foram realizados com **11 participantes**, abrangendo os três perfis de usuário do sistema com variados níveis de conhecimento tecnológico.

**Grupo A: Profissionais (Barbeiros)**
* **Carlos (45 anos):** Nível básico incompleto, conhecimento tecnológico básico.
* **Pedro (18 anos):** Nível superior incompleto, conhecimento tecnológico avançado.
* **José (70 anos):** Nível básico incompleto, conhecimento tecnológico básico.
* **Fernando (25 anos):** Nível superior completo, conhecimento tecnológico avançado.
* **Hugo (28 anos):** Nível superior completo, conhecimento tecnológico avançado.

**Grupo B: Clientes**
* **João (25 anos):** Estudante universitário, conhecimento tecnológico avançado.
* **Maria (35 anos):** Advogada, conhecimento tecnológico avançado.
* **Sérgio (70 anos):** Aposentado, conhecimento tecnológico básico.
* **Luan (40 anos):** Comerciante, conhecimento tecnológico básico.

**Grupo C: Administradores**
* **Rafael (40 anos):** Empresário, dono de rede de barbearia.
* **Leonardo (30 anos):** Sócio da barbearia, administra as barbearias.

---

## 2. Registro das Sessões (Resultados Detalhados)

### Cenário 1: Gestão de Agenda (Perfil Profissional)
**Objetivo:** Realizar cadastro, login e visualizar a agenda de horários.

| Usuário | Tempo (s) | Cliques | Conclusão | Erros | Feedback |
| :--- | :---: | :---: | :---: | :--- | :--- |
| **Carlos** | 30s | 20 | Sim | Erro de senha no login | Sugeriu lembrete de senha. |
| **Pedro** | 80s | 12 | Sim | Nenhum | Considerou o sistema "ok". |
| **José** | 40s | 18 | Sim | Nenhum | Avaliou como "Bom". |
| **Fernando**| 50s | 12 | Sim | Nenhum | Achou fácil de manipular. |
| **Hugo** | 80s | 10 | Sim | Nenhum | "Bom". |

<br>

### Cenário 2: Agendamento e Cancelamento (Perfil Cliente)
**Objetivo:** Realizar cadastro/login, agendar um corte e realizar o cancelamento posterior.

| Usuário | Tempo (s) | Cliques | Conclusão | Erros | Feedback |
| :--- | :---: | :---: | :---: | :--- | :--- |
| **João** | 120s | 8 | Sim | Nenhum | Eficiente. |
| **Maria** | 140s | 10 | Sim | Nenhum | Interface limpa e intuitiva. |
| **Sérgio** | 240s | 15 | Sim | Erro de digitação (usuário) | Interessante. |
| **Luan** | 180s | 13 | Sim | Nenhum | Rápido. |

<br>

### Cenário 3: Gestão e Relatórios (Perfil Administrador)
**Objetivo:** Acessar o painel administrativo e gerar relatórios de serviços.

| Usuário | Tempo (s) | Cliques | Conclusão | Erros | Feedback |
| :--- | :---: | :---: | :---: | :--- | :--- |
| **Rafael** | 120s | 8 | Sim | Nenhum | Bom. |
| **Leonardo**| 90s | 7 | Sim | Nenhum | Eficiente. |

---

## 3. Relatório Consolidado

### 3.1. Indicadores de Desempenho
* **Taxa de Sucesso Global:** 100% (Todos os usuários completaram as tarefas).
* **Taxa de Abandono:** 0%.

**Médias por Cenário:**
* **Cenário 1 (Profissional):** 56 segundos | ~14 cliques.
* **Cenário 2 (Cliente):** 170 segundos | ~11 cliques.
* **Cenário 3 (Admin):** 105 segundos | ~7 cliques.

### 3.2. Análise Qualitativa
* **Pontos Fortes:** O sistema foi elogiado pela eficiência e facilidade de uso geral. O módulo administrativo apresentou boa performance, com média de cliques baixa, indicando um fluxo de navegação otimizado.
* **Dificuldades:** As dificuldades concentraram-se na etapa de **Login/Autenticação** (Cenários 1 e 2). Usuários com menor familiaridade tecnológica (Carlos e Sérgio) cometeram erros de digitação de senha ou usuário, indicando a necessidade de melhores feedbacks visuais.

---

## 4. Plano de Ação e Melhorias

Com base nos resultados, foram definidas as seguintes ações para o próximo ciclo de desenvolvimento:

### 🔴 Problemas Críticos
*Situação:* Nenhum problema impeditivo foi identificado.
* **Ação Preventiva:** Manter rotina de testes automatizados no fluxo de Login e Cadastro para garantir a estabilidade atual.

### 🟡 Problemas Moderados
*Situação:* Dificuldade pontual de usuários idosos ou com menor letramento digital.
* **Ação:** Monitorar métricas de usabilidade especificamente para este público. Garantir que as fontes e contrastes estejam adequados (Acessibilidade).

### 🟢 Problemas Leves (Melhorias de UX)
*Problema:* Erros de digitação e falta de feedback no campo de senha.
* **Ação 1:** Implementar funcionalidade de **"Olho Mágico" (Mostrar/Ocultar Senha)** nos formulários de Login e Cadastro.
* **Ação 2:** Melhorar o destaque visual do link "Esqueci minha senha" na tela de login.
