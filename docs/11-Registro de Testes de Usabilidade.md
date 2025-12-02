# 11 – Registro de Testes de Usabilidade

> <span style="color:red">Pré-requisitos: [10 – Plano de Testes de Usabilidade](10-Plano%20de%20Testes%20de%20Usabilidade.md)</span>

## Introdução

O registro de testes de usabilidade é o artefato onde são documentadas as evidências da avaliação prática do sistema **iBarber**. Este documento consolida os dados coletados durante a observação dos usuários (perfis de Cliente, Profissional e Administrador) ao executarem tarefas críticas na aplicação.

O objetivo é validar se as funcionalidades implementadas atendem aos critérios de eficácia, eficiência e satisfação definidos no planejamento, além de gerar um plano de ação para correções.

---

## 1. Perfil dos Participantes

Os testes foram realizados com 15 participantes, divididos igualmente entre os três perfis de usuário do sistema.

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
* **Cláudia (30 anos):** Enfermeira, conhecimento tecnológico avançado.

**Grupo C: Administradores**
* **Ana (40 anos):** Administradora, conhecimento tecnológico avançado.
* **Patrícia (38 anos):** Administradora, conhecimento tecnológico avançado.
* **Luciana (47 anos):** Administradora, conhecimento tecnológico básico.
* **Rafael (40 anos):** Administrador, conhecimento tecnológico básico.
* **Leonardo (30 anos):** Administrador, conhecimento tecnológico avançado.

---

## 2. Registro das Sessões (Resultados Detalhados)

### Cenário 1: Gestão de Agenda (Perfil Profissional)
**Objetivo:** Realizar cadastro, login e gerenciar horários/serviços.

| Usuário | Tempo (s) | Cliques | Conclusão | Erros | Feedback |
| :--- | :---: | :---: | :---: | :--- | :--- |
| **Carlos** | 300s | 20 | Sim | Erro de senha no login | Sugeriu lembrete de senha. |
| **Pedro** | 180s | 12 | Sim | Nenhum | Considerou o sistema "ok". |
| **José** | 240s | 18 | Sim | Nenhum | Avaliou como "Bom". |
| **Fernando**| 150s | 12 | Sim | Nenhum | Achou fácil de manipular. |
| **Hugo** | 180s | 10 | Sim | Nenhum | Avaliou como "Bom". |

<br>

### Cenário 2: Agendamento e Cancelamento (Perfil Cliente)
**Objetivo:** Realizar cadastro/login, agendar um corte e realizar o cancelamento posterior.

| Usuário | Tempo (s) | Cliques | Conclusão | Erros | Feedback |
| :--- | :---: | :---: | :---: | :--- | :--- |
| **João** | 120s | 8 | Sim | Nenhum | Eficiente. |
| **Maria** | 125s | 9 | Sim | Nenhum | Muito útil. |
| **Sérgio** | 240s | 15 | Sim | Erro de digitação (usuário) | Interessante. |
| **Luan** | 180s | 13 | Sim | Nenhum | Rápido. |Rápido.
| **Cláudia** | 115s | 8 | Sim | Nenhum | Bom. |

<br>

### Cenário 3: Gestão e Relatórios (Perfil Administrador)
**Objetivo:** Acessar o painel administrativo e gerar relatórios de serviços.

| Usuário | Tempo (s) | Cliques | Conclusão | Erros | Feedback |
| :--- | :---: | :---: | :---: | :--- | :--- |
| **Ana** | 80s | 6 | Sim | Nenhum | Eficiente. |
| **Patrícia**| 70s | 5 | Sim | Nenhum | Completo. |
| **Luciana** | 100s | 7 | Sim | Nenhum | Fácil uso. |
| **Rafael** | 120s | 8 | Sim | Nenhum | Bom. |
| **Leonardo**| 90s | 7 | Sim | Nenhum | Eficiente. |

---

## 3. Relatório Consolidado

### 3.1. Indicadores de Desempenho
* **Taxa de Sucesso Global:** 100% (Todos os usuários completaram as tarefas, mesmo com dificuldades pontuais).
* **Taxa de Abandono:** 0%.

**Médias por Cenário:**
* **Cenário 1 (Profissional):** 210 segundos | ~14 cliques.
* **Cenário 2 (Cliente):** 156 segundos | ~10 cliques.
* **Cenário 3 (Admin):** 92 segundos | ~6 cliques.

### 3.2. Análise Qualitativa
* **Pontos Fortes:** O sistema foi unanimemente elogiado pela eficiência e facilidade de uso, especialmente no módulo administrativo, que obteve os tempos mais baixos de execução.
* **Dificuldades:** As únicas dificuldades encontradas concentraram-se na etapa de **Login/Autenticação** (Cenários 1 e 2), onde usuários com menor familiaridade tecnológica (Carlos e Sérgio) cometeram erros de digitação de senha ou usuário e sentiram falta de recursos de auxílio visual.

---

## 4. Plano de Ação e Melhorias

Com base nos resultados, foram definidas as seguintes ações para o próximo ciclo de desenvolvimento:

### 🔴 Problemas Críticos
*Situação:* Nenhum problema impeditivo foi identificado.
* **Ação Preventiva:** Manter rotina de testes automatizados no fluxo de Login e Cadastro para garantir estabilidade.

### 🟡 Problemas Moderados
*Situação:* Nenhum problema moderado recorrente.
* **Ação:** Continuar monitorando o tempo de execução dos usuários idosos (José e Sérgio) para garantir que futuras atualizações não aumentem a complexidade cognitiva.

### 🟢 Problemas Leves (Melhorias de UX)
*Problema:* Erros de digitação e falta de feedback no campo de senha.
* **Ação 1:** Implementar funcionalidade de **"Olho Mágico" (Mostrar/Ocultar Senha)** nos formulários de Login e Cadastro.
* **Ação 2:** Verificar se o link de "Esqueci minha senha" está visível e acessível o suficiente na tela de login.
