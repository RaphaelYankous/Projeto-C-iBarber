# 💈 Backlog do Projeto – Sistema de Agendamento para Barbearias (iBarber)

> <span style="color:red">Pré-requisitos: [Documentação de Especificação](02-Especificação%20do%20Projeto.md)</span>

Este documento detalha a metodologia de gerenciamento e desenvolvimento adotada pela equipe no projeto **iBarber**. A organização em Épicos e Sprints visa garantir a entrega contínua de valor.

---

## 📊 Status Geral
Legenda: 🔴 Alta Prioridade | 🟡 Média | 🟢 Baixa
Status: ✅ Concluído | 🚧 Em Andamento | 📅 A Fazer

---

## 📋 Product Backlog (Por Épicos)

### 🔐 Épico 1: Autenticação e Perfis de Usuário
| ID | História de Usuário | Prioridade | Status |
| :--- | :--- | :---: | :---: |
| **1.1** | Como **cliente**, quero me cadastrar com e-mail/telefone, para poder acessar o sistema. | 🔴 | ✅ |
| **1.2** | Como **profissional**, quero fazer login, para acessar minha agenda. | 🔴 | ✅ |
| **1.3** | Como **administrador**, quero me autenticar, para acessar o painel de controle. | 🔴 | ✅ |
| **1.4** | Como **usuário**, quero recuperar minha senha, para voltar a acessar o sistema. | 🔴 | ✅ |

### ✂️ Épico 2: Agendamento de Serviços
| ID | História de Usuário | Prioridade | Status |
| :--- | :--- | :---: | :---: |
| **2.1** | Como **cliente**, quero visualizar a lista de serviços, para escolher o que desejo. | 🔴 | ✅ |
| **2.2** | Como **cliente**, quero selecionar um barbeiro disponível, para ser atendido no horário escolhido. | 🔴 | ✅ |
| **2.3** | Como **cliente**, quero agendar um serviço em um dia e horário disponíveis. | 🔴 | ✅ |
| **2.4** | Como **cliente**, quero cancelar ou reagendar meu horário, caso seja necessário. | 🟡 | 🚧 |
| **2.5** | Como **profissional**, quero visualizar **apenas meus agendamentos**, enquanto o **Admin vê todos**. | 🔴 | 🚧 |

### 🛠️ Épico 3: Gestão Administrativa
| ID | História de Usuário | Prioridade | Status |
| :--- | :--- | :---: | :---: |
| **3.1** | Como **administrador**, quero cadastrar barbeiros (com horários), para seleção nos agendamentos. | 🔴 | ✅ |
| **3.2** | Como **administrador**, quero gerenciar os serviços oferecidos, para atualizar preços e descrições. | 🔴 | ✅ |

### 🔔 Épico 4: Notificações e Comunicação
| ID | História de Usuário | Prioridade | Status |
| :--- | :--- | :---: | :---: |
| **4.1** | Como **cliente**, quero receber uma confirmação de agendamento (e-mail). | 🟡 | ✅ |
| **4.1** | Como **cliente**, quero receber uma confirmação de alteração de senha (e-mail). | 🟡 | ✅ |

### 📊 Épico 5: Histórico e Usabilidade
| ID | História de Usuário | Prioridade | Status |
| :--- | :--- | :---: | :---: |
| **5.4** | Como **visitante**, quero ver uma **Landing Page** moderna explicando a barbearia. | 🟡 | 🚧 |

---

## 🚀 Plano de Sprints

### Sprint 1: Fundação (Duração: 2 semanas)
**Status:** ✅ Concluída
- [x] Configuração do ambiente de desenvolvimento e do repositório.
- [x] Desenvolvimento da autenticação básica (cadastro e login de clientes).
- [x] Criação da estrutura inicial do banco de dados (SQL Server).
- [x] Criação das telas de login, cadastro e recuperação de senha.

### Sprint 2: Segunda etapa (Duração: 2 semanas)
**Status:** ✅ Concluída
- [x] Implementação do fluxo de agendamento de serviços pelo cliente.
- [x] Desenvolvimento da visualização da agenda ("Meus Agendamentos" - Cliente).
- [x] Validação de horários disponíveis (Backend).

### Sprint 3: Administração e Comunicação (Duração: 2 semanas)
**Status:** ✅ Concluída
- [x] Desenvolvimento do módulo administrativo (CRUD de barbeiros e serviços).
- [x] Implementação de gestão de horários dos profissionais.
- [x] Configuração de notificações básicas (confirmação de agendamento por e-mail).
- [x] Deploy no Servidor (Azure/Ubuntu) e Configuração HTTPS.

### Sprint 4: Refinamento e Layolt no design e landing page (Duração: 2 semanas)
**Status:** 🚧 Em Andamento
- [x] Notificação de alteração de agendamento (Edição).
- [ ] **Reformulação visual da Landing Page (Home).**
- [ ] **Implementação da regra de acesso: Profissional vê apenas sua agenda vs Admin vê geral.**

### Sprint 5: Finalização do Projeto (Duração: 2 semanas)
**Status:** 📅 Planejada
- [ ] Realização de ajustes de usabilidade com base em feedback.
- [ ] Desenvolvimento das telas de estatísticas do profissional.
- [ ] Implementação da funcionalidade de exportação de relatórios (PDF/Excel).
- [ ] Execução dos testes finais e entrega do projeto.

---

## 🛠️ Stack Tecnológica Atual

* **Backend:** .NET 8 (C#)
* **Banco de Dados:** SQL Server 2022
* **Servidor:** Ubuntu 22.04 LTS (Nginx Reverse Proxy)
* **Segurança:** SSL/TLS (Let's Encrypt), Identity, BCrypt
* **Comunicação:** SMTP (Gmail)
