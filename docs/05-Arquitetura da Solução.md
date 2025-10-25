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
| `email`        | Atributo     | Endereço de e-mail, utilizado para login e notificações. |
| `telefone`     | Atributo     | Número de telefone para contato e lembretes. |
| `senha`        | Atributo     | Senha de acesso (deve ser armazenada com hash). |

### 1.2. Profissional
Armazena as informações dos barbeiros ou funcionários que prestam os serviços e possuem uma agenda a ser gerenciada.

| Atributo          | Chave / Tipo | Descrição                               |
| :---------------- | :----------- | :-------------------------------------- |
| `id_profissional` | **PK** | Identificador único do profissional.    |
| `nome`              | Atributo     | Nome completo do profissional.          |
| `telefone`     | Atributo     | Numero de telefone do profissional. |
| `Barbearia`     | *FK*     | Chave estrangeira que referencia a barbearia onde trabalha |

### 1.3. Administrador
Representa os usuários com permissões elevadas, responsáveis por gerenciar o funcionamento da barbearia no sistema.

| Atributo   | Chave / Tipo | Descrição                               |
| :--------- | :----------- | :-------------------------------------- |
| `id_admin` | **PK** | Identificador único do administrador.   |
| `nome`     | Atributo     | Nome completo do administrador.         |
| `cpf`     | Atributo     | Numero do cpf do administrador.         |
| `telefone`     | Atributo     | Numero de telefone do administrador.         |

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

# Projeto da Base de Dados - Ibarber

Este documento detalha a estrutura, os relacionamentos e os dados iniciais do banco de dados relacional projetado para o sistema **Ibarber**. O modelo foi concebido para suportar todas as funcionalidades principais da aplicação, desde o agendamento de clientes até a geração de relatórios administrativos.

## 3. Diagrama Entidade-Relacionamento

O diagrama a seguir representa visualmente o modelo conceitual, ilustrando as entidades como caixas e os relacionamentos entre elas como linhas. Os símbolos nas pontas das linhas indicam a cardinalidade da relação.

<img width="1035" height="688" alt="image" src="https://github.com/ICEI-PUC-Minas-PMV-ADS/pmv-ads-2025-2-e2-proj-int-t8-app-barbearia/blob/main/docs/img/09-diagrama%20de%20classe.jpeg?raw=true" />

## 2. Estrutura das Tabelas (DDL)
A seguir estão os scripts SQL (CREATE TABLE) para a criação de cada tabela no banco de dados.

2.1. Tabela Cliente
Armazena os dados dos clientes que utilizam o sistema.
```
CREATE TABLE Cliente (
    id_cliente INT PRIMARY KEY AUTO_INCREMENT,
    nome VARCHAR(100) NOT NULL,
    telefone VARCHAR(20),
    email VARCHAR(100) UNIQUE NOT NULL,
    senha VARCHAR(255) NOT NULL
);
```
## 2.2. Tabela Profissional
Armazena os dados dos barbeiros/profissionais da barbearia.
```
CREATE TABLE Profissional (
    id_profissional INT PRIMARY KEY AUTO_INCREMENT,
    nome VARCHAR(100) NOT NULL,
    especialidade VARCHAR(100)
);
```
## 2.3. Tabela Administrador
Armazena os usuários com permissões administrativas.
```
CREATE TABLE Administrador (
    id_admin INT PRIMARY KEY AUTO_INCREMENT,
    nome VARCHAR(100) NOT NULL
);
```

## 2.4. Tabela Servico
Catálogo de serviços oferecidos, com preço e duração.
```
CREATE TABLE Servico (
    id_servico INT PRIMARY KEY AUTO_INCREMENT,
    descricao VARCHAR(150) NOT NULL,
    preco DECIMAL(10,2) NOT NULL,
    duracao INT NOT NULL -- duração em minutos
);
```

## 2.5. Tabela Agendamento
Tabela principal que conecta clientes, profissionais e serviços em um horário específico.

```
CREATE TABLE Agendamento (
    id_agendamento INT PRIMARY KEY AUTO_INCREMENT,
    dataHora DATETIME NOT NULL,
    status VARCHAR(20) NOT NULL,
    id_cliente INT NOT NULL,
    id_profissional INT NOT NULL,
    id_servico INT NOT NULL,
    FOREIGN KEY (id_cliente) REFERENCES Cliente(id_cliente),
    FOREIGN KEY (id_profissional) REFERENCES Profissional(id_profissional),
    FOREIGN KEY (id_servico) REFERENCES Servico(id_servico)
);
```

## 2.6. Tabela Notificacao
Armazena lembretes e notificações relacionadas aos agendamentos.
```
CREATE TABLE Notificacao (
    id_notificacao INT PRIMARY KEY AUTO_INCREMENT,
    mensagem VARCHAR(255) NOT NULL,
    dataEnvio DATETIME NOT NULL,
    status VARCHAR(20) NOT NULL,
    id_agendamento INT NOT NULL,
    FOREIGN KEY (id_agendamento) REFERENCES Agendamento(id_agendamento)
);
```

## 2.7. Tabela Relatorio
Registra dados consolidados para fins de análise gerencial.

```
CREATE TABLE Relatorio (
    id_relatorio INT PRIMARY KEY AUTO_INCREMENT,
    periodo VARCHAR(50) NOT NULL,
    totalAgendamentos INT,
    receita DECIMAL(10,2),
    id_admin INT NOT NULL,
    FOREIGN KEY (id_admin) REFERENCES Administrador(id_admin)
);
```

## 3. Regras de Integridade e Relacionamentos
Chaves Primárias (PK): Todas as tabelas possuem uma coluna de identificação única (id_...) como chave primária.

Chaves Estrangeiras (FK): As relações entre as tabelas são mantidas por chaves estrangeiras, conforme a tabela abaixo:

| Tabela Origem | Chave Estrangeira  | Tabela Destino | Chave Primária   |
|---------------|--------------------|----------------|------------------|
| Agendamento   | id_cliente         | Cliente        | id_cliente       |
| Agendamento   | id_profissional    | Profissional   | id_profissional  |
| Agendamento   | id_servico         | Servico        | id_servico       |
| Notificacao   | id_agendamento     | Agendamento    | id_agendamento   |
| Relatorio     | id_admin           | Administrador  | id_admin         |

Integridade Referencial: A exclusão de registros em tabelas primárias (como Cliente, Profissional ou Servico) só deve ser permitida se não houver registros dependentes na tabela Agendamento.

## 4. Considerações Técnicas
Segurança de Senhas: As senhas na tabela Cliente devem ser armazenadas utilizando um algoritmo de hash seguro (ex: bcrypt ou Argon2). Nunca armazene senhas em texto plano.

Otimização de Consultas: Para melhorar o desempenho, recomenda-se a criação de índices em colunas frequentemente usadas em buscas, como email na tabela Cliente e dataHora na tabela Agendamento.

Melhorias Futuras: O modelo atual permite apenas um serviço por agendamento. Uma futura melhoria seria criar uma tabela de associação (Agendamento_Servico) para permitir múltiplos serviços em um único agendamento (relação N:M).

## 5. Script de Carga Inicial (DML)
O script SQL abaixo contém um conjunto de dados iniciais para popular o banco de dados, permitindo a realização de testes funcionais na aplicação.

```
-- Inserção de Clientes
INSERT INTO Cliente (nome, telefone, email, senha) VALUES
('Pedro Almeida', '31999990001', 'pedro.almeida@email.com', '$2a$12$...'); -- Exemplo com hash bcrypt
INSERT INTO Cliente (nome, telefone, email, senha) VALUES
('João Souza', '31999990002', 'joao.souza@email.com', '$2a$12$...');
INSERT INTO Cliente (nome, telefone, email, senha) VALUES
('Lucas Pereira', '31999990003', 'lucas.pereira@email.com', '$2a$12$...');

-- Inserção de Profissionais
INSERT INTO Profissional (nome, especialidade) VALUES
('Carlos Mendes', 'Corte de Cabelo'),
('Rafael Silva', 'Barba e Corte'),
('Diego Santos', 'Corte Infantil');

-- Inserção de Administradores
INSERT INTO Administrador (nome) VALUES
('André Bernardes'),
('Julio Nascimento');

-- Inserção de Serviços
INSERT INTO Servico (descricao, preco, duracao) VALUES
('Corte Masculino', 40.00, 30),
('Barba Completa', 25.00, 20),
('Corte + Barba', 60.00, 50),
('Corte Infantil', 30.00, 25);

-- Inserção de Agendamentos
INSERT INTO Agendamento (dataHora, status, id_cliente, id_profissional, id_servico) VALUES
('2025-09-20 14:00:00', 'Confirmado', 1, 1, 1),
('2025-09-20 15:00:00', 'Pendente', 2, 2, 3),
('2025-09-21 10:30:00', 'Confirmado', 3, 3, 4);

-- Inserção de Notificações
INSERT INTO Notificacao (mensagem, dataEnvio, status, id_agendamento) VALUES
('Seu corte está confirmado para 20/09 às 14h.', '2025-09-19 18:00:00', 'Enviado', 1),
('Lembrete: Corte + Barba amanhã às 15h.', '2025-09-19 19:00:00', 'Enviado', 2);

-- Inserção de Relatórios
INSERT INTO Relatorio (periodo, totalAgendamentos, receita, id_admin) VALUES
('Setembro/2025', 25, 1500.00, 1),
('Agosto/2025', 18, 980.00, 2);
```
