<div align="center">

# iBarber

Agendamento online e gestão para barbearias, com painéis para o cliente, o barbeiro e o dono da barbearia.

![.NET](https://img.shields.io/badge/.NET-8-512BD4?logo=dotnet&logoColor=white)
![ASP.NET Core MVC](https://img.shields.io/badge/ASP.NET_Core-MVC-512BD4?logo=dotnet&logoColor=white)
![Entity Framework Core](https://img.shields.io/badge/Entity_Framework_Core-8-68217A)
![SQL Server](https://img.shields.io/badge/SQL_Server-CC2927?logo=microsoftsqlserver&logoColor=white)
![Bootstrap](https://img.shields.io/badge/Bootstrap-7952B3?logo=bootstrap&logoColor=white)
![Chart.js](https://img.shields.io/badge/Chart.js-FF6384?logo=chartdotjs&logoColor=white)

[Capturas](#capturas) · [Como rodar](#como-rodar) · [Documentação](#documentação) · [Apresentação](#apresentação) · [Equipe](#equipe)

</div>

<br>

## Sobre

Em muitas barbearias o agendamento ainda é feito por telefone ou WhatsApp. O barbeiro para o corte para responder, os horários ficam anotados em papel, e o cliente esquece o compromisso ou não sabe quais horários estão livres.

O iBarber leva esse processo para a web. O cliente encontra as barbearias mais próximas, escolhe o profissional e os serviços e vê na hora os horários livres. O barbeiro acompanha a agenda do dia e bloqueia os horários em que não vai atender. O dono da barbearia cadastra unidades, serviços e equipe e acompanha o movimento, o faturamento e as avaliações num painel.

## Funcionalidades

**Cliente**
- Busca de barbearias por nome, bairro ou cidade, com opção de ordenar pela distância (GPS do navegador)
- Agendamento em 4 passos: barbearia, profissional, um ou mais serviços e horário livre; o sistema soma a duração e o preço
- Meus agendamentos: ver, editar ou cancelar, com o status de cada um (pendente, confirmado, concluído ou cancelado)
- Avaliação do atendimento com nota de 1 a 5 e comentário, depois que o horário é concluído
- E-mail de confirmação do agendamento e recuperação de senha por e-mail

**Barbeiro**
- Minha agenda: os atendimentos do dia, com cliente, serviço, duração e tempo total estimado, navegando dia a dia
- Bloqueios e folgas: reserva períodos em que não atende, que somem da lista de horários livres

**Administrador da barbearia**
- Visão geral com total de agendamentos, faturamento, gráfico de atendimentos, status, profissionais que mais faturaram e serviços mais procurados, filtrando por unidade e por período (hoje, 7 dias ou mês)
- Cadastro de barbearias (logo, endereço, localização, horário e dias de funcionamento), serviços (preço e duração) e profissionais, já criando o login do barbeiro
- Feedback dos clientes, com filtro por nota e por profissional

**Master**
- Gestão de todos os usuários e barbearias do sistema

Os agendamentos que já passaram são marcados como concluídos automaticamente, e o sistema não deixa marcar dois atendimentos no mesmo horário para o mesmo profissional.

## Capturas

<table>
  <tr>
    <td align="center" width="50%"><img src="docs/img/readme/inicio.png" alt="Página inicial"><br><sub>Página inicial</sub></td>
    <td align="center" width="50%"><img src="docs/img/readme/barbearias-proximas.png" alt="Barbearias ordenadas pela distância"><br><sub>Cliente: barbearias mais próximas</sub></td>
  </tr>
  <tr>
    <td align="center" width="50%"><img src="docs/img/readme/novo-agendamento.png" alt="Novo agendamento com horários livres"><br><sub>Cliente: novo agendamento com horários livres</sub></td>
    <td align="center" width="50%"><img src="docs/img/readme/meus-agendamentos.png" alt="Meus agendamentos"><br><sub>Cliente: meus agendamentos</sub></td>
  </tr>
  <tr>
    <td align="center" width="50%"><img src="docs/img/readme/agenda-barbeiro.png" alt="Agenda do dia do barbeiro"><br><sub>Barbeiro: agenda do dia</sub></td>
    <td align="center" width="50%"><img src="docs/img/readme/painel-admin.png" alt="Visão geral do administrador"><br><sub>Administrador: visão geral</sub></td>
  </tr>
  <tr>
    <td align="center" width="50%"><img src="docs/img/readme/avaliacoes.png" alt="Feedback dos clientes"><br><sub>Administrador: feedback dos clientes</sub></td>
    <td></td>
  </tr>
</table>

<sub>Telas do sistema rodando localmente, com dados fictícios.</sub>

## Arquitetura

```mermaid
graph LR
    Nav["Navegador<br/>Razor + Bootstrap + Chart.js"] -->|HTTP| MVC["ASP.NET Core MVC<br/>.NET 8"]
    MVC -->|Entity Framework Core| DB[("SQL Server")]
    MVC -->|SMTP| Mail["E-mail<br/>confirmação e senha"]
```

É uma aplicação web em ASP.NET Core MVC: os controllers recebem as ações de cada tela, o Entity Framework Core grava os dados no SQL Server e as páginas são montadas no servidor com Razor. O login usa cookie de autenticação, com as senhas guardadas com hash BCrypt, e cada perfil (Master, Admin, Barbeiro e Cliente) só acessa as telas que lhe cabem. Os e-mails saem por SMTP.

## Stack

| Camada | Tecnologias |
| :--- | :--- |
| Back-end | C#, .NET 8, ASP.NET Core MVC, autenticação por cookie, BCrypt.Net |
| Dados | Entity Framework Core 8, SQL Server (LocalDB no desenvolvimento) |
| Front-end | Razor, Bootstrap, Bootstrap Icons, jQuery Mask, Chart.js |
| Outros | Geolocalização do navegador, e-mail por SMTP (Gmail) |

## Como rodar

Pré-requisitos: [.NET 8 SDK](https://dotnet.microsoft.com/download) e SQL Server LocalDB (vem com o Visual Studio, na carga de trabalho "ASP.NET e desenvolvimento Web").

```bash
dotnet tool install --global dotnet-ef
dotnet ef migrations add Inicial
dotnet ef database update
dotnet run
```

Os comandos rodam na raiz do repositório. Os dois do meio criam o banco `iBarber` no LocalDB. Também dá para abrir o `iBarber.sln` no Visual Studio e apertar F5 depois de criar o banco.

Na primeira execução o sistema cria o usuário **Master**: login `iBarberMaster`, senha `123456`. Com ele você cadastra a barbearia, os serviços e os profissionais; os clientes criam a própria conta.

**E-mail (opcional):** para os e-mails de confirmação e de recuperação de senha funcionarem, coloque em `appsettings.json`, na seção `EmailSettings`, um e-mail do Gmail e uma [senha de app](https://support.google.com/accounts/answer/185833) dele. Sem isso o sistema funciona normalmente, só não envia e-mails.

## Documentação

A documentação completa do projeto está em [`docs/`](docs):

1. [Documentação de Contexto](docs/01-Documentação%20de%20Contexto.md): problema, objetivos, justificativa e público-alvo
2. [Especificação do Projeto](docs/02-Especificação%20do%20Projeto.md): personas, histórias de usuário e requisitos
3. [Metodologia](docs/03-Metodologia.md)
4. [Projeto de Interface](docs/04-Projeto%20de%20Interface.md)
5. [Arquitetura da Solução](docs/05-Arquitetura%20da%20Solução.md)
6. [Template Padrão da Aplicação](docs/06-Template%20Padrão%20da%20Aplicação.md)
7. [Programação de Funcionalidades](docs/07-Programação%20de%20Funcionalidades.md)
8. [Plano de Testes de Software](docs/08-Plano%20de%20Testes%20de%20Software.md) e [Registro](docs/09-Registro%20de%20Testes%20de%20Software.md)
9. [Plano de Testes de Usabilidade](docs/10-Plano%20de%20Testes%20de%20Usabilidade.md) e [Registro](docs/11-Registro%20de%20Testes%20de%20Usabilidade.md)
10. [Referências](docs/13-Referências.md)
11. [Backlog e Plano de Sprints](docs/15-Backlog%20e%20Plano%20de%20Sprints.md)
12. [Relatório de Contribuição](docs/14-Relatorio-de-Contribuicao.md)

## Apresentação

O vídeo de apresentação do projeto está em [`presentation/README.md`](presentation/README.md).

## Equipe

Projeto desenvolvido no 2º semestre de 2025 em Análise e Desenvolvimento de Sistemas da PUC Minas, no Eixo 2 (Desenvolvimento de uma Aplicação Interativa).

- André Ferreira Bernardes
- Julio de Oliveira Nascimento
- Kelven Rodrigues da Silva
- Letícia de Lima Batista
- Mariana Rodrigues de Oliveira Amorim
- Raphael Yankous Machado Clemente

**Orientador:** Neil Paiva Tizzo
