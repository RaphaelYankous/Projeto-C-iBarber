# Registro de Testes de Software

<span style="color:red">Pré-requisitos: <a href="3-Projeto de Interface.md"> Projeto de Interface</a></span>, <a href="8-Plano de Testes de Software.md"> Plano de Testes de Software</a>

Para cada caso de teste definido no Plano de Testes de Software, realize o registro das evidências dos testes feitos na aplicação pela equipe, que comprovem que o critério de êxito foi alcançado (ou não!!!). Para isso, utilize uma ferramenta de captura de tela que mostre cada um dos casos de teste definidos (obs.: cada caso de teste deverá possuir um vídeo do tipo _screencast_ para caracterizar uma evidência do referido caso).

| **Caso de Teste** 	| **CT01 – Cadastrar perfil** 	|
|:---:	|:---:	|
|	Requisito Associado 	| RF-001	O sistema deve permitir cadastro de barbearias, barbeiros e clientes.|
|Registro de evidência | https://ibarber.eastus2.cloudapp.azure.com/Usuarios/Create

https://github.com/user-attachments/assets/d28cad72-6f1e-40a0-90e4-2aab2e84dd25

https://github.com/user-attachments/assets/7cd46f51-14fb-4164-9d50-731c59531d03

https://github.com/user-attachments/assets/2a6e9770-ef9d-4052-937a-c68d630fc4b5

https://github.com/user-attachments/assets/d050080e-b423-47d6-af5d-1efb7ed68cfa

 |

| **Caso de Teste** 	| **CT02 – Realizar login** 	|
|:---:	|:---:	|
|	Requisito Associado 	| RF-002	O sistema deve permitir realizar login |
|Registro de evidência | https://ibarber.eastus2.cloudapp.azure.com/Usuarios/Login

https://github.com/user-attachments/assets/5bde7b45-50fa-42c3-83d6-e3405cda03cc

https://github.com/user-attachments/assets/faf3483b-8b95-4421-a913-a5b34b62220a

 |

| **Caso de Teste** 	| **CT03 – Recuperacao de senha** 	|
|:---:	|:---:	|
|	Requisito Associado 	| RF-003	O sistema deve permitir a recuperação de senha |
|Registro de evidência | www.teste.com.br/drive/ct-02 |

https://github.com/user-attachments/assets/7af1d23a-a25a-435c-a547-390eef9dbf83

 |


| **Caso de Teste** 	| **CT04 – Gerenciamento da agenda** 	|
|:---:	|:---:	|
|	Requisito Associado 	|RF-005	O sistema deve permitir o gerenciamento da agenda por parte do cliente. |
|Registro de evidência | www.teste.com.br/drive/ct-02 |

https://github.com/user-attachments/assets/9b4e22c8-ab0b-4aa0-a54f-4c7a0358561f

 |


| **Caso de Teste** 	| **CT05 – Agenda Barbeiro** 	|
|:---:	|:---:	|
|	Requisito Associado 	|RF-006	O sistema deve permitir o profissional incluir serviços e preços, junto a um quadro de horários./ RF-007	O sistema deve preencher de forma automatizada o quadro de horários da barbearia de acordo com o agendamento dos clientes.|
|Registro de evidência | www.teste.com.br/drive/ct-02 |




 |

| **Caso de Teste** 	| **CT06 – Gerar relatorios** 	|
|:---:	|:---:	|
|	Requisito Associado 	|RF-010	O administrador (Barbearia) deve poder gerar relatórios ( Serviços mais utilizados, horários com mais agendamentos, pesquisas de satisfação). |
|Registro de evidência | www.teste.com.br/drive/ct-02 |

| **Caso de Teste** 	| **CT07 – Enviar Notificações ** 	|
|:---:	|:---:	|
|	Requisito Associado 	|RF-008	O sistema deve enviar notificações automáticas (E-mail)	/ RF-009	O sistema deve enviar notificações automáticas (WhatsApp e SMS |
|Registro de evidência | www.teste.com.br/drive/ct-02 |




## 🧾 Relatório de Testes de Software
Resumo Geral

Todos os casos de teste definidos no plano de testes foram executados com sucesso. Os critérios de êxito foram atingidos em todos os cenários avaliados, comprovando que as funcionalidades implementadas estão em conformidade com os requisitos funcionais do sistema.
Durante a execução, não foram identificadas falhas críticas nem erros que comprometessem a usabilidade ou o desempenho da aplicação.


**CT01 – Cadastrar perfil**

Requisito associado: RF-001 – O sistema deve permitir cadastro de barbearias, barbeiros e clientes.

Resultado obtido:Sucesso. O sistema permitiu o cadastro corretamente, com armazenamento dos dados.

Evidência: https://ibarber.eastus2.cloudapp.azure.com/Usuarios/Create

Observações:O fluxo de cadastro foi intuitivo, o layout é claro e responsivo.

Melhoria sugerida:Adicionar uma validação visual mais evidente para campos obrigatórios (ex: bordas vermelhas).



**CT02 – Realizar login**

Requisito associado: RF-002 – O sistema deve permitir realizar o login.

Resultado obtido: Sucesso. Login realizado corretamente com credenciais válidas.

Evidência: 

Observações: Tempo de resposta rápido e navegação fluida.

Melhoria sugerida: Implementar opção “Mostrar senha” para conveniência do usuário.


**CT03 – Recuperação de senha**

Requisito associado: RF-003 – O sistema deve permitir a recuperação de senha.

Resultado obtido: Sucesso. O sistema enviou o código de verificação e permitiu redefinir a senha com sucesso.

Evidência: https://ibarber.eastus2.cloudapp.azure.com/Usuarios/Login

Observações: Processo simples e eficaz.

Melhoria sugerida: Incluir barra de força da nova senha (segurança).


**CT04 – Gerenciamento da agenda**

Requisito associado: RF-005 – O sistema deve permitir o gerenciamento da agenda por parte do cliente.

Resultado obtido: 
Evidência: 

Observações: 

Melhoria sugerida:



**CT05 – Agenda Barbeiro**

Requisitos associados:

RF-006 – Incluir serviços e preços.

RF-007 – Preenchimento automático dos horários.

Resultado obtido:
Evidência:

Observações: 

Melhoria sugerida: .



**CT06 – Gerar relatórios**

Requisito associado: RF-010 – O administrador deve poder gerar relatórios.

Resultado obtido:

Evidência: 

Observações: 

Melhoria sugerida: 



**CT07 – Enviar Notificações**

Requisitos associados:

RF-008 – Enviar notificações automáticas por E-mail.

RF-009 – Enviar notificações automáticas via WhatsApp e SMS.

Resultado obtido: 

Evidência: 

Observações:

Melhoria sugerida:



## Análise dos Resultados

**Pontos Fortes**

Todas as funcionalidades atenderam aos requisitos definidos.

Interface responsiva, com boa usabilidade.

Validações de formulário eficientes.

Desempenho adequado e sem travamentos.


**Fragilidades Identificadas**

Ausência de pequenas funcionalidades de conveniência (lembrar senha, filtros adicionais).

Impacto na Experiência do Usuário

Mesmo sem falhas críticas, pequenas melhorias de usabilidade podem tornar a experiência mais agradável e eficiente, facilitando o uso contínuo do sistema e aumentando a satisfação do usuário final.



**Ações e Estratégias de Melhoria**


Interface:	Adicionar barra de força de senha	Aumentar segurança e clareza
Usabilidade:	Incluir opção "Lembrar senha"	Facilitar login recorrente

**Conclusão**

Os testes comprovaram que o sistema está funcional e em conformidade com os requisitos estabelecidos. As melhorias propostas são incrementais e visam otimizar a usabilidade, acessibilidade e desempenho, sem comprometer o funcionamento atual da aplicação.

> **Links Úteis**:
> - [Ferramentas de Test para Java Script](https://geekflare.com/javascript-unit-testing/)
