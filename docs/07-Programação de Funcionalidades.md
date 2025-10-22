# Programação de Funcionalidades (INCLUIR A PROGRAMAÇAÕ DE FUNCIONALIDADE EM PROFUNDIDADE)

<span style="color:red">Pré-requisitos: <a href="2-Especificação do Projeto.md"> Especificação do Projeto</a></span>, <a href="3-Projeto de Interface.md"> Projeto de Interface</a>, <a href="4-Metodologia.md"> Metodologia</a>, <a href="3-Projeto de Interface.md"> Projeto de Interface</a>, <a href="5-Arquitetura da Solução.md"> Arquitetura da Solução</a>

Nesta seção, a implementação do sistema descrita por meio dos requisitos funcionais e/ou não funcionais. Nesta seção, é essencial relacionar os requisitos atendidos com os artefatos criados (código fonte) e com o(s) responsável(is) pelo desenvolvimento de cada artefato a cada etapa. Nesta seção também deverão ser apresentadas, se necessário, as instruções para acesso e verificação da **implementação que deve estar funcional no ambiente de hospedagem, OBRIGATORIAMENTE, a partir da Etapa 03**.

**O que DEVE ser utilizado para o desenvolvimento da aplicação:**
- Microsoft Visual Studio (IDE de Codificação)
- HTML e CSS (frontend)
- Javascript (frontend)
- C# (backend)
- MySQL ou SQLServer(Base de Dados)
- Bootstrap (template responsivo para frontend)
- Github (documentação e controle de versão)

**O que NÃO PODE ser utilizado:**
- Template React (e qualquer outro template - exceto o Bootstrap)
- Qualquer outra liguagem de programação diferente de C#

A tabela a seguir é um exemplo de como ela deverá ser preenchida considerando os artefatos desenvolvidos.

|ID    | Descrição do Requisito  | Artefatos produzidos | Aluno(a) responsável |
|------|-----------------------------------------|----|----|
|RF-001| O sistema deve permitir cadastro de barbearias, barbeiros e clientes. | Páginas HTML/CSS/JS de cadastro; Script de validação de formulário; Funções JavaScript para CRUD; Classes de modelo (Barbearia, Profissional, Cliente); Controladores de cadastro (); Scripts SQL de criação de tabelas.  | Kelven
|RF-002| O sistema deve permitir realizar o login |Página de login (); Script de autenticação (verificação de credenciais); Controlador de login (); Script de verificação de sessão; Função de redirecionamento por tipo de usuário. | Julio
|RF-003| O sistema deve permitir a recuperação de senha |Página de recuperação de senha (); Função de envio de código ou link de redefinição; Controlador de redefinição de senha ( ); Script de atualização da senha no banco de dados.  |Raphael
|RF-004| O sistema deve permitir o gerenciamento de cada  perfil. | Páginas de perfil (); Funções de edição e exclusão de conta; Controlador de perfil (); Funções para carregar dados do usuário autenticado.| Leticia
|RF-005| O sistema deve permitir o gerenciamento da agenda por parte do cliente |Página de agendamento (); Funções JavaScript de seleção de horário e serviço; Controlador de agenda ( ); Script SQL de armazenamento dos agendamentos.  |Andre
|RF-006| O sistema deve permitir a barbearia incluir serviços e preços, junto a um quadro de horários | Página de gerenciamento de serviços (); Controlador de serviços (); Script SQL de inserção/atualização de serviços e horários; Funções de validação de preços. |Mariana
|RF-007| O sistema deve preencher de forma automatizada o quadro de horários da barbearia de acordo com o agendamento dos clientes. | Script JavaScript ou função backend para atualização automática da agenda; Controlador de atualização de horários (); Código SQL para sincronização de agendamentos; Função de atualização em tempo real.|Kelven
|RF-008| O sistema deve enviar notificações automáticas (E-mail) |Função backend para envio de e-mails (); Template HTML de e-mail; Configuração de SMTP; Script de agendamento de envio automático. |Julio
|RF-009| O sistema deve enviar notificações automáticas (WhatsApp e SMS) | Funções backend para envio de mensagens (); Tabela SQL Notificacao para registro de mensagens; Script de agendamento de envio automático; Funções de controle de status de envio e logs de erro. |Raphael
|RF-010| O administrador (Barbearia) deve poder gerar relatórios ( Serviços mais utilizados, horários com mais agendamentos, pesquisas de satisfação)   |Controlador de relatórios ( ); Scripts SQL de consultas para serviços, horários e pesquisas de satisfação; Funções de geração de gráficos e tabelas; Rotas para exportação de relatórios; Funções de validação de filtros e período do relatório |Leticia



# Instruções de acesso

Não deixe de informar o link onde a aplicação estiver disponível para acesso (por exemplo: https://adota-pet.herokuapp.com/src/index.html).

Se houver usuário de teste, o login e a senha também deverão ser informados aqui (por exemplo: usuário - admin / senha - admin).

O link e o usuário/senha descritos acima são apenas exemplos de como tais informações deverão ser apresentadas.

> **Links Úteis**:
>
> - [Trabalhando com HTML5 Local Storage e JSON](https://www.devmedia.com.br/trabalhando-com-html5-local-storage-e-json/29045)
> - [JSON Tutorial](https://www.w3resource.com/JSON)
> - [JSON Data Set Sample](https://opensource.adobe.com/Spry/samples/data_region/JSONDataSetSample.html)
> - [JSON - Introduction (W3Schools)](https://www.w3schools.com/js/js_json_intro.asp)
> - [JSON Tutorial (TutorialsPoint)](https://www.tutorialspoint.com/json/index.htm)
