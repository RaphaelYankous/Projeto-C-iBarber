# 9 – Programação de Funcionalidades

> <span style="color:red">Pré-requisitos: [Especificação do Projeto](2-Especificação%20do%20Projeto.md), [Projeto de Interface](3-Projeto%20de%20Interface.md), [Arquitetura da Solução](5-Arquitetura%20da%20Solução.md)</span>

Nesta seção, é apresentada a implementação do sistema **iBarber**, relacionando os requisitos funcionais com os artefatos de código desenvolvidos (Controllers, Models, Views e Scripts). A aplicação foi desenvolvida utilizando a arquitetura **MVC (Model-View-Controller)** com **ASP.NET Core 8**, **Entity Framework** e **SQL Server**, hospedada em ambiente Linux (Ubuntu) no Microsoft Azure.

---

## 9.1. Tabela de Rastreabilidade (Requisitos x Artefatos)

A tabela abaixo relaciona os requisitos funcionais com as classes, métodos e arquivos específicos desenvolvidos.

| ID | Descrição do Requisito | Artefatos Produzidos (Código Fonte) | Aluno(a) Responsável |
|---|---|---|---|
| **RF-001** | O sistema deve permitir cadastro de barbearias, barbeiros e clientes. | **Controllers:** `UsuariosController.cs` (Action: Create), `ProfissionaisController.cs`, `BarbeariasController.cs`, `AgendamentosController.cs`, `HomeController.cs`, `ServicosController.cs` . <br> **Models:** `Agendamento.cs`, `AppDbContext`, `ErrorViewModel.cs`, `Servico.cs`,  `Usuario.cs`, `Profissional.cs`, `Barbearia.cs`. <br> **Views:** `Agendamento/Create.cshtml`, `Agendamento/Details.cshtml`, `Agendamento/Delete.cshtml`, `Agendamento/Edit.cshtml`, `Agendamento/Index.cshtml`, `Agendamento/MeusAgendamentos.cshtml`, `Usuarios/Create.cshtml`, `Usuarios/Details.cshtml`, `Usuarios/Edit.cshtml`, `Usuarios/Index.cshtml`, `Usuarios/Delete.cshtml`, `Usuarios/AccessDenied.cshtml`, `Usuarios/ForgotPassword.cshtml`, `Usuarios/Login.cshtml`, `Usuarios/ResetPassword.cshtml`, `Home/Index.cshtml`, `Home/Privacy.cshtml`, `Profissionais/Create.cshtml`, `Profissionais/Details.cshtml`, `Profissionais/Edit.cshtml`,  `Profissionais/Delete.cshtml`, `Barbearias/Create.cshtml`, `Barbearias/Delete.cshtml`, `Barbearias/Details.cshtml`, `Barbearias/Edit.cshtml`, `Barbearias/Index.cshtml`, `Servicos/Create.cshtml`, `Servicos/Delete.cshtml`, `Servicos/Details.cshtml`, `Servicos/Edit.cshtml`, `Servicos/Index.cshtml`, `Shared/_Layout.cshtml`, `Shared/ValidationScriptsPartial.cshtml`, `Shared/Error.cshtml`, `_ViewImports`, `_ViewStart` . <br> **Banco:** Migrations (`20251122123744_projetocomEmail.cs`, `20251123130356_projetoFinal.cs`,  `AppDbContextModelSnapshot.cs` ). | Kelven |
| **RF-002** | O sistema deve permitir realizar o login. | **Controller:** `UsuariosController.cs` (Action: Login). <br> **Segurança:** `Program.cs` (Configuração de CookieAuthentication), `BCrypt.Net` (Hash de senha). <br> **View:** `Usuarios/Login.cshtml`. | Julio |
| **RF-003** | O sistema deve permitir a recuperação de senha. | **Controller:** `UsuariosController.cs` (Actions: ForgotPassword, ResetPassword). <br> **Lógica:** Geração de Token GUID e envio via SMTP. <br> **Views:** `ForgotPassword.cshtml`, `ResetPassword.cshtml`. | Raphael |
| **RF-004** | O sistema deve permitir o gerenciamento de cada perfil. | **Controller:** `UsuariosController.cs` (Actions: Edit, Details). <br> **Logica:** Validação `User.Identity.Name` para restrição de acesso. <br> **View:** `Usuarios/Edit.cshtml` (com bloqueio de campos sensíveis). | Leticia |
| **RF-005** | O sistema deve permitir o gerenciamento da agenda por parte do cliente. | **Controller:** `AgendamentosController.cs` (Actions: Create, MeusAgendamentos, Edit, Delete, Detaisl). <br> **Model:** `Agendamento.cs`. <br> **View:** `Agendamentos/Create.cshtml`, `MeusAgendamentos.cshtml`. | Andre |
| **RF-006** | O sistema deve permitir a barbearia incluir serviços e preços, junto a um quadro de horários. | **Controller:** `ServicosController.cs`, `ProfissionaisController.cs` (Campos: `HorarioInicio`, `HorarioFim`, `DiasTrabalho`). <br> **View:** `Servicos/Create.cshtml`. | Mariana |
| **RF-007** | O sistema deve preencher de forma automatizada o quadro de horários de acordo com o agendamento. | **Lógica Backend:** Método `GetHorariosDisponiveis` em `AgendamentosController.cs`. <br> **Algoritmo:** Verifica colisão de horários no SQL e dias de trabalho do profissional. <br> **Frontend:** AJAX/JSON para atualizar dropdown de horas. | Kelven |
| **RF-008** | O sistema deve enviar notificações automáticas (E-mail). | **Biblioteca:** `MailKit` e `MimeKit`. <br> **Config:** `appsettings.json` (EmailSettings). <br> **Implementação:** Disparo no `Post: Create` e `Post: Edit` de `AgendamentosController`. | Julio |
| **RF-009** | O sistema deve enviar notificações automáticas (WhatsApp e SMS). | *Previsto para próxima etapa.* <br> **Estrutura:** Integração via API (Twilio ou similar) a ser adicionada nos Controllers de Agendamento. | Raphael |
| **RF-010** | O administrador deve poder gerar relatórios. | *Previsto para próxima etapa.* <br> **Controller:** `RelatoriosController.cs`. <br> **Queries:** LINQ (`GroupBy`, `Count`) para estatísticas de agendamentos. | Leticia |

---

## 9.2. Detalhamento da Implementação (Em Profundidade)

Abaixo são destacados os algoritmos e lógicas mais complexas desenvolvidas para atender aos requisitos críticos do sistema.

### A. Lógica de Disponibilidade de Horários (RF-007)
Para impedir que dois clientes marquem o mesmo horário e respeitar a jornada de trabalho do barbeiro, foi implementado um algoritmo no backend que retorna apenas os "slots" livres.

* **Arquivo:** `Controllers/AgendamentosController.cs`
* **Método:** `GetHorariosDisponiveis(int profissionalId, string data, int duracaoMinutos)`

**Funcionamento:**
1.  Recebe a data e o profissional selecionado.
2.  Verifica no banco se o profissional trabalha naquele dia da semana (Campo `DiasTrabalho`).
3.  Busca todos os agendamentos já existentes no banco para aquele dia.
4.  Gera uma lista de horários (de 30 em 30 min) baseado no `HorarioInicio` e `HorarioFim` do profissional.
5.  Remove da lista os horários que colidem com agendamentos existentes.
6.  Retorna um JSON para o Frontend renderizar o campo de seleção.

### B. Envio de E-mail Transacional (RF-008)
Utilizamos a biblioteca **MailKit** para envio via SMTP autenticado, garantindo que o cliente receba confirmações.

* **Arquivo:** `Controllers/AgendamentosController.cs` e `UsuariosController.cs`
* **Configuração:** `appsettings.json`

**Trecho de Código (Configuração SMTP):**
```csharp
using (var client = new SmtpClient())
{
    client.CheckCertificateRevocation = false; // Ajuste para ambiente de dev/local
    await client.ConnectAsync(_configuration["EmailSettings:MailServer"], int.Parse(_configuration["EmailSettings:MailPort"]), SecureSocketOptions.StartTls);
    await client.AuthenticateAsync(_configuration["EmailSettings:SenderEmail"], _configuration["EmailSettings:Password"]);
    await client.SendAsync(emailMessage);
    await client.DisconnectAsync(true);
}
