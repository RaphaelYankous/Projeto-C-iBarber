# Especificações do Projeto

Pré-requisitos: <a href="01-Documentação de Contexto.md"> Documentação de Contexto

A especificação do projeto foi realizada com base em técnicas de Design Thinking, elaboração de Personas, Histórias de Usuário e elicitação de Requisitos Funcionais e Não Funcionais. Essas ferramentas permitiram compreender o problema sob a ótica dos usuários, identificar necessidades reais e definir as funcionalidades prioritárias para a aplicação.

## Personas

<img width="1536" height="1024" alt="João" src="https://github.com/user-attachments/assets/48e0d103-7527-4222-907a-4c177f6ef177" alt="Persona1"/>
<img width="1536" height="1024" alt="Maria Souza" src="https://github.com/user-attachments/assets/19e6c215-eaf8-415e-bda1-049f147f315d" alt="Persona2"/>
<img width="1536" height="1024" alt="Perfil de Carlos Mendes, Barbeiro" src="https://github.com/user-attachments/assets/56c2430c-d3bf-432e-8adc-71a3745af607" alt="Persona3"/>
<img width="1536" height="1024" alt="Perfil de Ana Oliveira" src="https://github.com/user-attachments/assets/79e16f27-668c-4901-a4c7-a2111f756bb5" alt="Persona4"/>
<img width="1536" height="1024" alt="Pedro Almeida" src="https://github.com/user-attachments/assets/0d2cda75-8e6b-4592-9af9-72bd620283b5" alt="Persona5"/>

## Histórias de Usuários

Com base na análise das personas forma identificadas as seguintes histórias de usuários:

|EU COMO... `PERSONA`| QUERO/PRECISO ... `FUNCIONALIDADE` |PARA ... `MOTIVO/VALOR`                 |
|--------------------|------------------------------------|----------------------------------------|
|João (Cliente)  | Agendar meu corte pelo celular           | Ter praticidade e evitar ligações               |
|Maria (Cliente)       | Receber lembretes automáticos                 | Não esquecer meus compromissos |
|Carlos (Admin)  | Ver minha agenda organizada em tempo real           | Evitar conflitos de horário               |
|Ana (Admin)      | Ter relatórios de agendamentos e faturamento                 | Controlar melhor o negócio |
|Pedro (Admin) | Gerenciar horários e organizar agenda     | Busca organizar seu trabalho         |

## Requisitos

As tabelas que se seguem apresentam os requisitos funcionais e não funcionais que detalham o escopo do projeto.

### Requisitos Funcionais

### Requisitos Funcionais

|ID    | Descrição do Requisito  | Prioridade |
|------|-----------------------------------------|----|
|RF-001| O sistema deve permitir cadastro de barbearias, barbeiros e clientes. | ALTA | 
|RF-002| O sistema deve permitir realizar o login | ALTA |
|RF-003| O sistema deve permitir a recuperação de senha | MÉDIA |
|RF-004| O sistema deve permitir o gerenciamento de cada  perfil. | ALTA | 
|RF-005| O sistema deve permitir o gerenciamento da agenda por parte do cliente | ALTA |
|RF-006| O sistema deve permitir a barbearia incluir serviços e preços, junto a um quadro de horários | ALTA |
|RF-007| O sistema deve preencher de forma automatizada o quadro de horários da barbearia de acordo com o agendamento dos clientes. | ALTA |
|RF-008| O sistema deve enviar notificações automáticas (E-mail) | ALTA |
|RF-009| O sistema deve enviar notificações automáticas (WhatsApp e SMS) | BAIXA |
|RF-010| O administrador (Barbearia) deve poder gerar relatórios ( Serviços mais utilizados, horários com mais agendamentos, pesquisas de satisfação)   | ALTA |

### Requisitos não Funcionais

|ID     | Descrição do Requisito  |Prioridade |
|-------|-------------------------|----|
|RNF-001| O sistema deve ser responsivo (PC, tablet e celular) | ALTA | 
|RNF-002| O sistema deve ser seguro (autenticação e criptografia) |  ALTA |
|RNF-003| O sistema deve suportar múltiplos barbeiros e serviços | MÉDIA | 


## Restrições

O projeto está restrito pelos itens apresentados na tabela a seguir.

|ID| Restrição                                             |
|--|-------------------------------------------------------|
|01| O sistema deverá ser desenvolvido em C#, HTML, CSS e JavaScript |

## Diagrama de Casos de Uso

<img width="687" height="610" alt="Barbearia - Diagrama de Caso de Uso (3)" src="https://github.com/user-attachments/assets/64c86d2f-7387-4b97-af74-0cb5a8917eb4" />

![Diagrama em branco](https://github.com/user-attachments/assets/ab90488a-3708-4f32-9591-c0abe4d0e017)




