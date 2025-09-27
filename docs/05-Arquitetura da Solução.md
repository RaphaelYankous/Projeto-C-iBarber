# Arquitetura da Solução

<span style="color:red">Pré-requisitos: <a href="04-Projeto de Interface.md"> Projeto de Interface</a></span>

Definição de como o software é estruturado em termos dos componentes que fazem parte da solução e do ambiente de hospedagem da aplicação.

## Introdução

Este documento apresenta os artefatos essenciais que definem a arquitetura de software e a estrutura de dados para o projeto **Ibarber**. A modelagem é um processo sequencial e integrado, composto por três etapas fundamentais:

1.  **Diagrama de Classes:** Define a estrutura e o comportamento do software.
2.  **Modelo ER (Entidade-Relacionamento):** Traduz essa estrutura para um nível conceitual dos dados.
3.  **Projeto da Base de Dados:** Materializa o modelo conceitual em um formato físico (tabelas, colunas e chaves).

A construção coesa desses três elementos é crucial para garantir a consistência, facilitar a implementação e assegurar a qualidade final do sistema.

---

## 1. Diagrama de Classes

O Diagrama de Classes é uma representação visual da estrutura do software. Ele descreve as classes que o sistema terá, seus atributos (dados) e métodos (operações), além dos relacionamentos entre elas. Este diagrama serve como um "projeto" para os desenvolvedores construírem o código-fonte da aplicação.

![Diagrama de Classes](https://github.com/xSC4Rx/pmv-ads-2025-2-e2-proj-int-t8-app-barbearia/blob/main/docs/img/diagrama%20de%20classes.png?raw=true)


---

## 2. Modelo ER (Projeto Conceitual)

O Modelo Entidade-Relacionamento (Modelo ER) funciona como uma ponte entre o Diagrama de Classes e o banco de dados. Ele representa, de forma conceitual, como as principais entidades (objetos, coisas) se relacionam entre si, focando exclusivamente na estrutura dos dados que serão armazenados.

---

## 3. Projeto da Base de Dados

O Projeto da Base de Dados é a materialização do Modelo ER em uma estrutura física e lógica. Aqui, as entidades conceituais se transformam em **tabelas**, os atributos em **colunas**, e os relacionamentos são implementados através de **chaves primárias e estrangeiras**. Esta é a representação final que será usada para criar e gerenciar o banco de dados do sistema.
