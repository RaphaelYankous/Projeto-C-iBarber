
# Projeto de Interface

<span style="color:red">Pré-requisitos: <a href="02-Especificação do Projeto.md"> Documentação de Especificação</a></span>

## Diagrama de Fluxo



<img width="385" height="340" alt="Diagrama" src="https://github.com/xSC4Rx/pmv-ads-2025-2-e2-proj-int-t8-app-barbearia/blob/main/docs/img/Diagrama%20de%20Fluxo.png?raw=true" />

## Userflow

O fluxograma apresentado na figura 1 mostra o fluxo de interação do usuário pelas telas do sistema. Cada uma das telas deste fluxo é detalhada na seção de Protótipo de baixa fidelidade que se segue.

<img width="385" height="340" alt="Diagrama" src="https://github.com/ICEI-PUC-Minas-PMV-ADS/pmv-ads-2025-2-e2-proj-int-t8-app-barbearia/blob/main/docs/img/11.png?raw=true" />

### Protótipo de baixa fidelidade

As telas do sistema apresentam uma estrutura comum que é apresentada na figura 2. Nesta estrutura existem 3 grandes blocos, descritos a seguir. São eles:
<ul>
  <li>Cabeçalho - local onde estão dispostos o nome da aplicação web e navegação principal do site (menu da aplicação);</li>
  <li>Conteúdo - apresenta o conteúdo da tela em questão;</li>
  <li>Rodapé - apresenta informações sobre os direitos autorais.</li>
</ul>

<figure> 
  <img src="https://user-images.githubusercontent.com/100447878/164074128-7b006e50-8621-4964-b0fd-07a90e626673.png"
    <figcaption>Figura 2 - Estrutura padrão do site
</figure> 

<hr>

 <h3>
  <b>Tela - Home page</b>
 </h3>
<p>A tela Home page apresenta um menu superior, que permite ter acesso às funcionalidades, Calculadoras, Histórico, Metas, Contato, e opções de Login e Cadastro.</p>
  
![perfil](https://github.com/user-attachments/assets/99a7b05a-7107-486a-bc66-61104ec5e3b8)


## Wireframes

Os wireframes são protótipos utilizados no design de interfaces para representar a estrutura de um site e o relacionamento entre suas páginas. Eles funcionam como ilustrações do layout e da disposição dos elementos essenciais da interface.

Fluxo Comum / Inicial
1. Wireframe: Homepage (Página Inicial)
Objetivo: Apresentar a proposta de valor e ser o ponto de partida para clientes e barbearias.
Elementos: Layout com um grande campo de busca de endereço como foco principal e chamadas para ação (CTAs) claras para "Login" e "Cadastre-se".
  
<img width="512" height="512" alt="image" src="https://github.com/user-attachments/assets/af23bcdc-a488-425f-8705-639b1e83ee96" />




2. Wireframe: Cadastro (Seleção de Perfil)
Objetivo: Direcionar o usuário para o formulário de cadastro correto, conforme o fluxograma.

Elementos:
Título: "Como você deseja se cadastrar?"
Botão/Opção 1: "Sou Cliente"
Botão/Opção 2: "Sou Barbeiro / Dono de Barbearia"

<img width="512" height="512" alt="image" src="https://github.com/user-attachments/assets/f48a8c14-46d5-4839-a9e4-2758f3564744" />




3. Wireframe: Cadastro de Cliente
   
Objetivo: Coletar as informações específicas do cliente.

Elementos:
Título: "Crie sua Conta de Cliente"
Formulário com os campos: Nome Completo, Idade, CPF, Endereço (com busca de CEP), Email, Senha.
Botão: "Cadastrar".
 
<img width="512" height="512" alt="image" src="https://github.com/user-attachments/assets/33a67da5-920c-4a90-9ef2-51f665e8e250" />




4. Wireframe: Login
Objetivo: Permitir o acesso e oferecer uma saída caso o usuário esqueça a senha.

Elementos:
Campos: Email, Senha.
Botão: "Entrar".
Link: "Esqueceu sua senha?". Este link levaria para uma nova tela simples.

<img width="512" height="512" alt="image" src="https://github.com/user-attachments/assets/a45fe570-f11c-4a1d-ae95-aaa61ac7db57" />



4.1. Wireframe: Tela de Recuperação de Senha

Objetivo: Permitir a recuperação da senha.

Elementos:
Título: "Recupere seu Acesso"
Texto explicativo: "Digite seu email e enviaremos um link para redefinir sua senha."
Campo: Email
Botão: "Enviar Link de Recuperação"

<img width="512" height="512" alt="image" src="https://github.com/user-attachments/assets/4ad0cd16-90e1-4bdf-95a5-293941be8c32" />




Fluxo do Cliente (Após Login)
Aqui começa a jornada de agendamento do cliente.

1.Wireframe: Página de Resultados da Busca (Após Inserir CEP)

Objetivo: Mostrar as barbearias próximas, com a opção de selecionar para ver os serviços e agendar.

Elementos:
Informações da barbearia (fotos, endereço, mapa).
Seção "Ordenar por distancia": Ordena as barbearias por proximidade do cep cadastrado.
Seção "Ordenar por Avaliação": Ordena as barbearias por nivel de avaliação dos clientes.
Seção "Mais resultados": Carrega resultados de barbearias alem dos disponíveis.

<img width="512" height="512" alt="image" src="https://github.com/user-attachments/assets/f1547ec4-1aa3-4a50-a0d5-7082f31e8621" />




2. Wireframe: Agendamento - Passo 1: Seleção de Barbeiro

Objetivo: Após o cliente clicar em "Agendar" em um serviço, ele deve escolher com qual profissional deseja ser atendido.

Elementos:
Resumo: "Você está agendando: [Nome do Serviço]".
Título: "Com qual profissional você gostaria de agendar?"
Lista de barbeiros que realizam aquele serviço, com foto, nome e um botão "Selecionar".

<img width="512" height="512" alt="image" src="https://github.com/user-attachments/assets/13260de4-5831-47f5-aa0c-2d4843a4e963" />




3. Wireframe: Agendamento - Passo 2: Seleção de Data e Horário

Objetivo: Mostrar os horários e serviços disponíveis especificamente para o barbeiro selecionado.

Elementos:
Resumo: "Agendando [Nome do Serviço] com [Nome do Barbeiro]".
Calendário para selecionar o dia.
Grid de horários/serviços disponíveis para aquele dia e profissional. Horários ocupados ficam desabilitados.

<img width="512" height="512" alt="image" src="https://github.com/user-attachments/assets/0cfdff6a-85ab-4049-9268-e61021e1a17b" />




4. Wireframe: Confirmação do Agendamento

Objetivo: Apresentar um resumo final para o cliente confirmar.

Elementos:
Título: "Revise e Confirme"
Resumo completo: Barbearia, Serviço, Barbeiro, Data, Horário e Preço.
Botão: "Confirmar Agendamento".

<img width="512" height="512" alt="image" src="https://github.com/user-attachments/assets/aeff77ec-4ca5-499d-9b0a-e0e0e770238d" />




Fluxo do Dono da Barbearia (Painel de Controle)
Telas para o gerenciamento do negócio.

1. Wireframe: Dashboard do Dono da Barbearia

Objetivo: Visão geral da agenda e acesso rápido às ferramentas de gerenciamento.

Elementos:
Visão da agenda do dia/semana.
Menu de Navegação/Botões para: "Gerenciar Serviços", "Gerenciar Barbeiros", "Configurar Horários", "Relatórios".

<img width="512" height="512" alt="image" src="https://github.com/user-attachments/assets/d330f8e3-b896-482b-8474-8089c23bd815" />




2. Wireframe: Perfil da Barbearia (com Barbeiros)

Objetivo: Visão geral da barbearia e acesso rápido às ferramentas de gerenciamento.

Elementos:
Visão da barbearia 
Menu de Navegação/Botões para: "Galeria de fotos", "informações da barbearia", "Nossos Barbeiros", "Nossos Serviços".

<img width="512" height="512" alt="image" src="https://github.com/user-attachments/assets/02787da1-8c4a-4597-894d-fe1f064fa88a" />




3. Wireframe: Gerenciamento de Barbeiros

Objetivo: Permitir que o dono adicione ou remova profissionais da sua barbearia.

Elementos:
Botão: "Adicionar Novo Barbeiro" (abre um formulário para cadastrar ou convidar por email).
Lista dos barbeiros já vinculados, com opções para "Editar" ou "Remover".

<img width="512" height="512" alt="image" src="https://github.com/user-attachments/assets/5401278f-0775-4c23-aa49-765fe823128b" />




7. Wireframe: Gerenciamento de Horários (Quadro de Horário por Barbeiro)

Objetivo: Configurar a jornada de trabalho de cada profissional.

Elementos:
Dropdown/Seletor: "Configurar agenda para: [Nome do Barbeiro]".
Grid da semana (Segunda a Domingo) onde o dono pode marcar os dias de trabalho e definir os horários de início, fim e pausas para o barbeiro selecionado.
Botão: "Salvar Agenda do Profissional".

<img width="512" height="512" alt="image" src="https://github.com/user-attachments/assets/3f4cb1d9-0d0b-43ab-98f8-7656863f4863" />








