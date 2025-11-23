# 08 – Plano de Testes de Software

> <span style="color:red">Pré-requisitos: [Especificação do Projeto](2-Especificação%20do%20Projeto.md), [Programação de Funcionalidades](9-Programação%20de%20Funcionalidades.md)</span>

## 1. Introdução e Objetivo

O objetivo deste plano é definir a estratégia de validação do software **iBarber**, garantindo que as funcionalidades críticas (Agendamento, Autenticação e Gestão) atendam aos requisitos especificados e que o sistema seja robusto contra falhas comuns, como conflitos de horário e violação de acesso.

## 2. Estratégia de Teste

A abordagem de testes para o iBarber será híbrida, combinando testes manuais (funcionais) e a estrutura para testes automatizados (unitários).

- **Testes Unitários (Backend):** Focados na validação das regras de negócio complexas implementadas nos *Controllers*, especificamente a lógica de verificação de disponibilidade de horários.
- **Testes Funcionais (Caixa Preta):** Executados manualmente via navegador para validar o fluxo de ponta a ponta (E2E) e a usabilidade.
- **Testes de Regressão:** Re-execução dos casos de teste críticos após cada *deploy* ou alteração significativa no código.

## 3. Ferramentas Utilizadas

| Tipo | Ferramenta | Finalidade |
|---|---|---|
| **Framework de Teste** | **xUnit** | Padrão para testes unitários em .NET Core. |
| **Mocking** | **Moq** (Opcional) | Simular o comportamento do Banco de Dados (`AppDbContext`) nos testes unitários. |
| **Teste Manual** | **Google Chrome / Edge** | Navegadores para execução dos cenários E2E e validação via *DevTools*. |
| **Banco de Dados** | **SQL Server LocalDB** | Ambiente isolado para testes de integração de dados. |
| **SMTP Fake** | **Papercut SMTP** ou **Gmail** | Para validar o envio de e-mails sem spamar contas reais. |

## 4. Casos de Teste (Cenários de Validação)

Abaixo estão listados os casos de teste (CT) prioritários para a validação do MVP.

### 4.1. Módulo de Autenticação e Perfil

| ID | Cenário | Passos de Execução | Resultado Esperado |
|---|---|---|---|
| **CT-01** | Login com sucesso | 1. Acessar `/Usuarios/Login`. <br> 2. Informar e-mail e senha corretos. <br> 3. Clicar em "Entrar". | Redirecionamento para a Home e menu alterado (aparecer "Logout"). |
| **CT-02** | Login com falha | 1. Acessar `/Usuarios/Login`. <br> 2. Informar senha errada. <br> 3. Clicar em "Entrar". | Mensagem de erro "Usuário ou senha errados" exibida na tela. |
| **CT-03** | Restrição de Acesso (Admin) | 1. Logar como Cliente (`cliente@teste.com`). <br> 2. Tentar acessar a URL `/Profissionais/Create` (exclusiva de Admin). | Redirecionamento para página de "Acesso Negado" ou Login. |
| **CT-04** | Recuperação de Senha (Fluxo) | 1. Clicar em "Esqueci minha senha". <br> 2. Informar e-mail válido. <br> 3. Verificar Caixa de Entrada. | Recebimento do e-mail com Token e Link para redefinição. |

### 4.2. Módulo de Agendamento (Core Business)

| ID | Cenário | Passos de Execução | Resultado Esperado |
|---|---|---|---|
| **CT-05** | Agendamento com Sucesso | 1. Logar como Cliente. <br> 2. Selecionar Barbeiro e Data. <br> 3. Escolher horário livre (ex: 14:00). <br> 4. Salvar. | Mensagem de sucesso, redirecionamento para "Meus Agendamentos" e recebimento de **E-mail de Confirmação**. |
| **CT-06** | Bloqueio de Horário Duplicado | 1. Cliente A agenda dia 10/11 às 15:00 com Barbeiro X. <br> 2. Cliente B tenta agendar dia 10/11 às 15:00 com Barbeiro X. | O sistema não deve listar o horário das 15:00 ou deve exibir erro de "Horário Indisponível" ao tentar salvar. |
| **CT-07** | Edição de Agendamento | 1. Acessar "Meus Agendamentos". <br> 2. Editar um agendamento futuro. <br> 3. Mudar o serviço ou horário. | Dados atualizados no banco e envio de **E-mail de Alerta de Alteração**. |
| **CT-08** | Segurança de Dados (Isolamento) | 1. Logar como Cliente A. <br> 2. Tentar acessar via URL o agendamento do Cliente B (`/Agendamentos/Edit/{ID_DO_B}`). | O sistema deve retornar erro 403 (Forbidden) ou 404 (Not Found). |

### 4.3. Módulo Administrativo

| ID | Cenário | Passos de Execução | Resultado Esperado |
|---|---|---|---|
| **CT-09** | Cadastro de Profissional | 1. Logar como Admin. <br> 2. Cadastrar novo barbeiro com dias de trabalho específicos (ex: Terça e Quinta). | Profissional salvo. Ao tentar agendar com ele na Segunda-feira, não deve haver horários. |
| **CT-10** | Visualização Geral | 1. Logar como Admin. <br> 2. Acessar lista de Agendamentos. | Deve visualizar os agendamentos de **todos** os clientes. |

## 5. Evidências de Testes (Exemplo de Execução)

> *Esta seção deve ser preenchida durante a execução dos testes com prints ou logs.*

**Exemplo de Falha Identificada e Corrigida:**
* **Falha:** Ao editar um agendamento, o campo "Cliente" permitia alterar o dono do agendamento.
* **Correção:** Alteração na View `Edit.cshtml` para tornar o campo `readonly` e validação no Controller para impedir a mudança do `UsuarioId`.
* **Reteste:** Passou (O campo agora é apenas visual).

## 6. Critérios de Aprovação

O software será considerado apto para a entrega final se:
1.  **100% dos Casos Críticos (CT-01, CT-05, CT-06)** forem aprovados.
2.  Não houver bugs impeditivos (que fecham a aplicação ou impedem o fluxo principal).
3.  A integração com o serviço de E-mail estiver funcional em ambiente de produção (Azure).
4.  O certificado HTTPS estiver válido e ativo.
