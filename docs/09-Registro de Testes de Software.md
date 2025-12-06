# Registro de Testes de Software

<span style="color:red">Pré-requisitos: <a href="3-Projeto de Interface.md"> Projeto de Interface</a></span>, <a href="8-Plano de Testes de Software.md"> Plano de Testes de Software</a>

Para cada caso de teste definido no Plano de Testes de Software, realize o registro das evidências dos testes feitos na aplicação pela equipe, que comprovem que o critério de êxito foi alcançado (ou não!!!). Para isso, utilize uma ferramenta de captura de tela que mostre cada um dos casos de teste definidos (obs.: cada caso de teste deverá possuir um vídeo do tipo _screencast_ para caracterizar uma evidência do referido caso).

| **Caso de Teste** 	| **CT01 – Cadastrar perfil** 	|
|:---:	|:---:	|
|	Requisito Associado 	| RF-001	O sistema deve permitir cadastro de barbearias, barbeiros e clientes.|
|Registro de evidência | https://ibarber.eastus2.cloudapp.azure.com/Usuarios/Create



https://github.com/user-attachments/assets/1c6a9a4f-2f25-442e-bd35-58ae125d7ec6



| **Caso de Teste** 	| **CT02 – Realizar login** 	|
|:---:	|:---:	|
|	Requisito Associado 	| RF-002	O sistema deve permitir realizar login |
|Registro de evidência | https://ibarber.eastus2.cloudapp.azure.com/Usuarios/Login



https://github.com/user-attachments/assets/449e69b5-9a5a-4b78-9564-4a3581314816



| **Caso de Teste** 	| **CT03 – Recuperacao de senha** 	|
|:---:	|:---:	|
|	Requisito Associado 	| RF-003	O sistema deve permitir a recuperação de senha |
|Registro de evidência | https://ibarber.eastus2.cloudapp.azure.com/Usuarios/EsqueceuSenha



https://github.com/user-attachments/assets/022827eb-30de-48ee-9c46-46e80ff072ba



| **Caso de Teste** 	| **CT04 – Gerenciamento da agenda** 	|
|:---:	|:---:	|
|	Requisito Associado 	|RF-005	O sistema deve permitir o gerenciamento da agenda por parte do cliente. |
|Registro de evidência | https://ibarber.eastus2.cloudapp.azure.com/Agendamentos/MeusAgendamentos



https://github.com/user-attachments/assets/3f1b3fdb-d8bf-47de-8a41-e8f38cb5ec98



## 🧾 Relatório de Testes de Software
Resumo Geral

Todos os casos de teste definidos no plano de testes foram executados com sucesso. Os critérios de êxito foram atingidos em todos os cenários avaliados, comprovando que as funcionalidades implementadas estão em conformidade com os requisitos funcionais do sistema.
Durante a execução, não foram identificadas falhas críticas nem erros que comprometessem a usabilidade ou o desempenho da aplicação.


**CT01 – Cadastrar perfil**

Requisito associado: RF-001 – O sistema deve permitir cadastro de barbearias, profissionais e clientes.

Resultado obtido:Sucesso. O sistema permitiu o cadastro corretamente, com armazenamento dos dados.

Evidência: https://ibarber.eastus2.cloudapp.azure.com/Usuarios/Create

Observações:O fluxo de cadastro foi intuitivo, o layout é claro e responsivo.

Melhoria sugerida:Adicionar uma validação visual mais evidente para campos obrigatórios (ex: bordas vermelhas).



**CT02 – Realizar login**

Requisito associado: RF-002 – O sistema deve permitir realizar o login.

Resultado obtido: Sucesso. Login realizado corretamente com credenciais válidas.

Evidência: https://ibarber.eastus2.cloudapp.azure.com/Usuarios/EsqueceuSenha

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
<img width="1498" height="563" alt="image" src="https://github.com/user-attachments/assets/4e164355-0580-413a-b67e-2878d14e7eea" />


**CT05 – Agenda Barbeiro**

Requisitos associados:

RF-006 – Incluir serviços e preços.
<img width="1442" height="810" alt="image" src="https://github.com/user-attachments/assets/76d2f0db-8134-4fd8-83c2-a00d2d57bf52" />


**CT06 – Enviar Notificações**

Requisitos associados:

RF-008 – Enviar notificações automáticas por E-mail.


Resultado obtido: 
<img width="944" height="420" alt="image" src="https://github.com/user-attachments/assets/623b9000-4fb7-4788-8774-2ecce2866122" />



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
