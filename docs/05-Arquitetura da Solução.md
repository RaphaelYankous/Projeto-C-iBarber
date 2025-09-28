# Arquitetura da Solução

<span style="color:red">Pré-requisitos: <a href="04-Projeto de Interface.md"> Projeto de Interface</a></span>

Definição de como o software é estruturado em termos dos componentes que fazem parte da solução e do ambiente de hospedagem da aplicação.


## 1. Diagrama de Classes

O Diagrama de Classes é uma representação visual da estrutura do software. Ele descreve as classes que o sistema terá, seus atributos (dados) e métodos (operações), além dos relacionamentos entre elas. Este diagrama serve como um "projeto" para os desenvolvedores construírem o código-fonte da aplicação.

![Diagrama de Classes](https://github.com/xSC4Rx/pmv-ads-2025-2-e2-proj-int-t8-app-barbearia/blob/main/docs/img/diagrama%20de%20classes.png?raw=true)


---

## 2. Modelo ER (Projeto Conceitual)

# Modelo Entidade-Relacionamento (MER) – Projeto Conceitual

## Introdução

O Modelo Entidade-Relacionamento (MER) é o primeiro passo na criação de uma arquitetura de dados sólida e representa a estrutura conceitual do banco de dados do sistema **Ibarber**. Este modelo serve como um mapa de alto nível, identificando as principais entidades (ou "objetos") do sistema, os atributos que as descrevem e os relacionamentos que as conectam.

O objetivo deste documento é fornecer uma visão clara e abstrata dos dados, que servirá como base para o projeto lógico e, posteriormente, para a implementação física do banco de dados, garantindo que todas as regras de negócio e requisitos de informação sejam atendidos.

---

## 1. Entidades e Atributos

Uma **entidade** representa um objeto do mundo real sobre o qual desejamos armazenar informações (ex: um Cliente, um Serviço). Os **atributos** são as propriedades ou características que descrevem essa entidade (ex: o nome e o e-mail de um Cliente).

A seguir, são detalhadas as entidades que compõem o sistema e seus respectivos atributos.

### 1.1. Cliente
Esta entidade é fundamental para o sistema, pois representa o usuário final que irá agendar e consumir os serviços. Todos os agendamentos e históricos são vinculados a um cliente.

| Atributo     | Chave / Tipo | Descrição                                 |
| :----------- | :----------- | :---------------------------------------- |
| `id_cliente` | **PK** | Identificador único e sequencial do cliente. |
| `nome`         | Atributo     | Nome completo do cliente.                 |
| `telefone`     | Atributo     | Número de telefone para contato e lembretes. |
| `email`        | Atributo     | Endereço de e-mail, utilizado para login e notificações. |
| `senha`        | Atributo     | Senha de acesso (deve ser armazenada com hash). |

### 1.2. Profissional
Armazena as informações dos barbeiros ou funcionários que prestam os serviços e possuem uma agenda a ser gerenciada.

| Atributo          | Chave / Tipo | Descrição                               |
| :---------------- | :----------- | :-------------------------------------- |
| `id_profissional` | **PK** | Identificador único do profissional.    |
| `nome`              | Atributo     | Nome completo do profissional.          |
| `especialidade`     | Atributo     | Especialidade principal do profissional (ex: "Corte", "Barba"). |

### 1.3. Administrador
Representa os usuários com permissões elevadas, responsáveis por gerenciar o funcionamento da barbearia no sistema.

| Atributo   | Chave / Tipo | Descrição                               |
| :--------- | :----------- | :-------------------------------------- |
| `id_admin` | **PK** | Identificador único do administrador.   |
| `nome`     | Atributo     | Nome completo do administrador.         |

### 1.4. Serviço
Define o catálogo de serviços oferecidos pela barbearia, incluindo informações essenciais para o agendamento.

| Atributo     | Chave / Tipo | Descrição                                 |
| :----------- | :----------- | :---------------------------------------- |
| `id_servico` | **PK** | Identificador único do serviço.           |
| `descricao`    | Atributo     | Descrição detalhada do que o serviço inclui. |
| `preco`        | Atributo     | Valor monetário do serviço.               |
| `duracao`      | Atributo     | Duração estimada do serviço em minutos, essencial para o cálculo da agenda. |

### 1.5. Agendamento
Esta é a entidade central do sistema, que conecta as demais para registrar a marcação de um serviço por um cliente com um profissional específico.

| Atributo          | Chave / Tipo | Descrição                                     |
| :---------------- | :----------- | :-------------------------------------------- |
| `id_agendamento`  | **PK** | Identificador único do agendamento.           |
| `dataHora`        | Atributo     | Data e hora exatas em que o serviço será realizado. |
| `status`          | Atributo     | Status atual do agendamento (ex: "Confirmado", "Pendente", "Cancelado"). |
| `id_cliente`      | **FK** | Chave estrangeira que referencia o `Cliente`.   |
| `id_profissional` | **FK** | Chave estrangeira que referencia o `Profissional`. |
| `id_servico`      | **FK** | Chave estrangeira que referencia o `Serviço`.    |

### 1.6. Notificação
Registra todas as comunicações automáticas enviadas aos clientes, como lembretes e confirmações, garantindo um histórico de contato.

| Atributo         | Chave / Tipo | Descrição                                    |
| :--------------- | :----------- | :------------------------------------------- |
| `id_notificacao` | **PK** | Identificador único da notificação.          |
| `mensagem`       | Atributo     | O conteúdo da mensagem que foi enviada.      |
| `dataEnvio`      | Atributo     | Data e hora do envio da notificação.         |
| `status`         | Atributo     | Status da notificação (ex: "Enviado", "Falhou"). |
| `id_agendamento` | **FK** | Chave estrangeira que referencia o `Agendamento` que originou a notificação. |

### 1.7. Relatório
Entidade para armazenar dados gerenciais consolidados, permitindo a análise de desempenho da barbearia.

| Atributo            | Chave / Tipo | Descrição                                     |
| :------------------ | :----------- | :-------------------------------------------- |
| `id_relatorio`      | **PK** | Identificador único do relatório.             |
| `periodo`           | Atributo     | Período de referência do relatório (ex: "Setembro/2025"). |
| `totalAgendamentos` | Atributo     | Número total de agendamentos no período.      |
| `receita`           | Atributo     | Receita total gerada no período.              |
| `id_admin`          | **FK** | Chave estrangeira que referencia o `Administrador` que gerou o relatório. |

---

## 2. Relacionamentos e Cardinalidade

Os relacionamentos definem como as entidades interagem entre si. A **cardinalidade** (ex: 1..N, "um para muitos") estabelece as regras de negócio sobre quantos registros de uma entidade podem se conectar a outra, garantindo a integridade dos dados.

| Entidade 1      | Relacionamento | Entidade 2    | Cardinalidade | Descrição                                                   |
| :-------------- | :------------- | :------------ | :------------ | :---------------------------------------------------------- |
| **Cliente** | *realiza* | **Agendamento** | `1..N`        | Um cliente pode realizar muitos agendamentos, mas cada agendamento pertence a um único cliente. |
| **Profissional**| *atende* | **Agendamento** | `1..N`        | Um profissional pode atender múltiplos agendamentos, mas cada agendamento é atendido por um único profissional. |
| **Serviço** | *compõe* | **Agendamento** | `1..N`        | Um mesmo serviço pode estar presente em vários agendamentos, mas cada agendamento possui um único serviço principal. |
| **Agendamento** | *dispara* | **Notificação** | `1..N`        | Um agendamento pode gerar várias notificações (confirmação, lembrete), mas cada notificação se refere a um único agendamento. |
| **Administrador**| *gera* | **Relatório** | `1..N`        | Um administrador pode gerar múltiplos relatórios, mas cada relatório é gerado por um único administrador. |

---

## 3. Diagrama Entidade-Relacionamento

O diagrama a seguir representa visualmente o modelo conceitual, ilustrando as entidades como caixas e os relacionamentos entre elas como linhas. Os símbolos nas pontas das linhas indicam a cardinalidade da relação.

    ```mermaid
    erDiagram
        Cliente ||--o{ Agendamento : "realiza"
        Profissional ||--o{ Agendamento : "atende"
        Servico ||--o{ Agendamento : "compõe"
        Agendamento ||--o{ Notificacao : "dispara"
        Administrador ||--o{ Relatorio : "gera"
    
        Cliente {
            INT id_cliente PK
            VARCHAR nome
            VARCHAR email
        }
    
        Profissional {
            INT id_profissional PK
            VARCHAR nome
            VARCHAR especialidade
        }
    
        Administrador {
            INT id_admin PK
            VARCHAR nome
            VARCHAR empresa
            VARCHAR profissional
        }
    
        Servico {
            INT id_servico PK
            VARCHAR descricao
            DECIMAL preco
        }
    
        Agendamento {
            INT id_agendamento PK
            DATETIME dataHora
            VARCHAR status
            INT id_cliente FK
            INT id_profissional FK
            INT id_servico FK
        }
    
        Notificacao {
            INT id_notificacao PK
            VARCHAR mensagem
            DATETIME dataEnvio
            INT id_agendamento FK
        }
    
        Relatorio {
            INT id_relatorio PK
            VARCHAR periodo
            DECIMAL receita
            INT id_admin FK
        }
    
---
## 3. Projeto da Base de Dados

O Projeto da Base de Dados é a materialização do Modelo ER em uma estrutura física e lógica. Aqui, as entidades conceituais se transformam em **tabelas**, os atributos em **colunas**, e os relacionamentos são implementados através de **chaves primárias e estrangeiras**. Esta é a representação final que será usada para criar e gerenciar o banco de dados do sistema.
