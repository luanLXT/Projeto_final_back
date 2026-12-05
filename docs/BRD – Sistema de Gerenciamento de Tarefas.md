# BRD – Sistema de Gerenciamento de Tarefas

Dec 4, 2026 · @ola

Este BRD define o que o Sistema de Gerenciamento de Tarefas (nome provisório: **TaskFlow**) precisa entregar ao negócio. Ele é a base do ERS, que vai detalhar os requisitos funcionais e técnicos.

## Identificação do documento

| Campo | Valor |
| --- | --- |
| Projeto | TaskFlow – Sistema de Gerenciamento de Tarefas |
| Documento | BRD – Business Requirements Document |
| Versão | 1.0 |
| Autor | \[Seu nome completo\] |
| Disciplina / Turma | \[Nome da disciplina – turma\] |
| Professor | \[Nome do professor\] |
| Instituição | \[Nome da instituição\] |

**Histórico de versões**

| Versão | Data | Autor | Descrição |
| --- | --- | --- | --- |
| 1.0 | 04/12/2026 | \[Seu nome\] | Versão inicial do BRD |

## 1. Introdução

### 1.1 Objetivo do documento

Este documento registra as necessidades de negócio, os objetivos, os stakeholders e as regras que o TaskFlow deve atender. Ele serve de acordo entre o autor e o professor (cliente/avaliador) sobre **o que** será construído, antes de definir **como** no ERS.

### 1.2 Escopo do projeto

O TaskFlow é uma aplicação web com API REST para pessoas organizarem suas tarefas pessoais ou de estudo. Cada usuário cria uma conta, faz login e gerencia somente as próprias tarefas.

**Dentro do escopo**

- Cadastro de usuário e login com autenticação segura (senha com hash e token JWT)
- CRUD completo de tarefas: criar, listar, visualizar, editar e excluir
- Status da tarefa: Pendente, Em andamento e Concluída
- Prioridade da tarefa: Baixa, Média e Alta
- Data de vencimento e identificação de tarefas atrasadas
- Filtros e ordenação por status, prioridade e data de vencimento
- Categorias para agrupar tarefas (ex.: Faculdade, Trabalho, Pessoal)
- Painel com resumo: total de tarefas por status e quantidade de atrasadas
- Tela de login e telas de gestão de tarefas no front-end
- Documentação da API no Swagger

**Fora do escopo (nesta versão)**

- Compartilhamento de tarefas entre usuários ou equipes
- Notificações por e-mail, SMS ou push
- Aplicativo mobile nativo
- Anexos de arquivos nas tarefas
- Integração com calendários externos (Google, Outlook)
- Recuperação de senha por e-mail

### 1.3 Problema ou oportunidade de negócio

Estudantes e profissionais costumam controlar tarefas em anotações soltas, mensagens para si mesmos ou na memória. O resultado são prazos perdidos, falta de clareza sobre o que é mais urgente e nenhuma visão do andamento do trabalho.

A oportunidade é oferecer um lugar único e seguro onde a pessoa registra cada tarefa com prazo, prioridade e status. Assim ela sabe a qualquer momento o que está pendente, o que está atrasado e o que deve fazer primeiro.

## 2. Objetivos de Negócio

O TaskFlow existe para que o usuário saiba, em poucos segundos, o que precisa fazer, em que ordem e o que está atrasado.

| ID | Objetivo | Como será percebido |
| --- | --- | --- |
| OB01 | Centralizar as tarefas do usuário em um único lugar | Todas as tarefas ficam acessíveis após o login, sem anotações paralelas |
| OB02 | Aumentar a produtividade pela priorização | O usuário ordena as tarefas por prioridade e prazo e sabe o que fazer primeiro |
| OB03 | Reduzir prazos perdidos | Tarefas vencidas e não concluídas aparecem destacadas como atrasadas |
| OB04 | Dar visibilidade do andamento | O painel mostra quantas tarefas estão pendentes, em andamento e concluídas |
| OB05 | Garantir a privacidade dos dados | Cada usuário acessa somente as próprias tarefas, com senha protegida por hash |
| OB06 | Reduzir erros de cadastro | O sistema valida os dados e mostra mensagens claras quando algo está errado |

## 3. Stakeholders

Como o projeto é individual, o autor acumula os papéis de analista, desenvolvedor e testador.

| Stakeholder | Papel | Interesses | Responsabilidades |
| --- | --- | --- | --- |
| Usuário final | Quem usa o sistema no dia a dia | Organizar tarefas com rapidez, ver prazos e prioridades, manter os dados privados | Cadastrar-se, manter as próprias tarefas atualizadas |
| Autor do projeto (\[Seu nome\]) | Analista, desenvolvedor, testador e gestor | Entregar o sistema completo, no prazo e com boa nota | Levantar requisitos, planejar, codificar, testar, documentar e apresentar |
| Professor da disciplina | Cliente e avaliador | Verificar se os requisitos mínimos da disciplina foram atendidos com qualidade | Definir os critérios, tirar dúvidas, avaliar a entrega e a apresentação |
| Turma (colegas) | Público da apresentação | Entender a solução e as tecnologias usadas | Assistir à demonstração e fazer perguntas |

## 4. Requisitos de Negócio

São 12 requisitos: 9 essenciais para a entrega e 3 desejáveis, que agregam valor se houver tempo. Cada um será desdobrado em requisitos funcionais no ERS.

| ID | Requisito de negócio | Objetivo atendido | Prioridade |
| --- | --- | --- | --- |
| RB01 | O sistema deve permitir que uma pessoa crie sua própria conta de usuário | OB01, OB05 | Essencial |
| RB02 | O sistema deve permitir acesso somente a usuários autenticados por login e senha | OB05 | Essencial |
| RB03 | O sistema deve permitir que o usuário cadastre tarefas com título, descrição, prioridade e data de vencimento | OB01 | Essencial |
| RB04 | O sistema deve permitir consultar, editar e excluir as tarefas cadastradas | OB01 | Essencial |
| RB05 | O sistema deve controlar o status de cada tarefa (Pendente, Em andamento, Concluída) | OB04 | Essencial |
| RB06 | O sistema deve permitir classificar as tarefas por prioridade (Baixa, Média, Alta) | OB02 | Essencial |
| RB07 | O sistema deve permitir filtrar e ordenar tarefas por status, prioridade e vencimento | OB02 | Essencial |
| RB08 | O sistema deve identificar as tarefas atrasadas | OB03 | Essencial |
| RB09 | O sistema deve garantir que cada usuário veja e altere somente as próprias tarefas | OB05 | Essencial |
| RB10 | O sistema deve permitir agrupar tarefas em categorias criadas pelo usuário | OB01, OB02 | Desejável |
| RB11 | O usuário precisa acompanhar um resumo com a quantidade de tarefas por status e as atrasadas | OB04 | Desejável |
| RB12 | O sistema deve permitir que o usuário consulte e atualize os dados do próprio perfil | OB05 | Desejável |

## 5. Regras de Negócio

As regras abaixo valem para todas as telas e endpoints. A API deve rejeitar qualquer operação que as viole, com uma mensagem clara.

| ID | Regra de negócio | Requisito relacionado |
| --- | --- | --- |
| RN01 | O e-mail é único: não pode existir mais de um usuário com o mesmo e-mail | RB01 |
| RN02 | A senha deve ter no mínimo 8 caracteres, com pelo menos uma letra e um número | RB01 |
| RN03 | A senha nunca é guardada em texto puro; o sistema armazena apenas o hash (ex.: BCrypt) | RB01, RB02 |
| RN04 | Após 5 tentativas de login erradas seguidas, a conta fica bloqueada por 15 minutos | RB02 |
| RN05 | A sessão (token) expira em 1 hora; depois disso, o usuário precisa fazer login de novo | RB02 |
| RN06 | O usuário só pode ver, editar ou excluir tarefas e categorias que ele mesmo criou | RB09 |
| RN07 | O título da tarefa é obrigatório e tem de 3 a 100 caracteres; a descrição tem no máximo 500 | RB03 |
| RN08 | Toda tarefa nova começa com status Pendente; se a prioridade não for informada, ela é Média | RB03, RB05, RB06 |
| RN09 | A data de vencimento, quando informada na criação, não pode ser anterior à data atual | RB03 |
| RN10 | Os status seguem a ordem Pendente → Em andamento → Concluída; uma tarefa concluída pode ser reaberta para Pendente | RB05 |
| RN11 | Ao concluir uma tarefa, o sistema registra a data e a hora da conclusão | RB05, RB11 |
| RN12 | Uma tarefa é atrasada quando a data de vencimento já passou e o status não é Concluída | RB08 |
| RN13 | Uma tarefa concluída não pode ter título, descrição ou prazo editados; antes, ela precisa ser reaberta | RB04, RB05 |
| RN14 | A exclusão de uma tarefa pede confirmação do usuário e não pode ser desfeita | RB04 |
| RN15 | O nome da categoria é único para cada usuário; uma categoria com tarefas não pode ser excluída | RB10 |

## 6. Fluxos de Processo

Dois processos definem o sistema: o acesso (login) e o ciclo de vida de cada tarefa. Ambos mostram o funcionamento futuro, com o TaskFlow em uso.

### 6.1 Login

&#91;embedded content: fluxo de login · 1 decisão, 1 retorno\]

Uma senha errada volta para a tela de login; com a senha correta, a API gera o token e mostra a lista de tarefas.

### 6.2 Ciclo de vida da tarefa

&#91;embedded content: ciclo de vida da tarefa · 3 status\]

Toda tarefa nasce Pendente. "Atrasada" não é um status: é uma marcação calculada para tarefas Pendentes ou Em andamento com prazo vencido.

## 7. Critérios de Sucesso

A solução atende ao negócio quando todos os requisitos essenciais (RB01 a RB09) funcionam na demonstração e as metas abaixo são comprovadas no documento de evidências.

| ID | Critério | Meta | Como verificar |
| --- | --- | --- | --- |
| CS01 | Requisitos essenciais implementados | 9 de 9 (100%) | Roteiro de demonstração percorrendo RB01 a RB09 |
| CS02 | Cadastro rápido de tarefa | Até 30 segundos e no máximo 3 cliques após o login | Teste cronometrado com um colega |
| CS03 | Senhas protegidas | 0 senhas em texto puro no banco | Consulta à tabela de usuários mostrando só hashes |
| CS04 | Isolamento entre usuários | 0 acessos a tarefas de outro usuário | Teste chamando a API com o token de outro usuário (deve retornar 403 ou 404) |
| CS05 | Atrasadas identificadas corretamente | 100% das tarefas vencidas e não concluídas marcadas | Teste automatizado da regra RN12 |
| CS06 | Testes automatizados | No mínimo 5 testes, todos passando | Relatório de execução dos testes (ex.: dotnet test) |
| CS07 | API documentada | 100% dos endpoints descritos no Swagger | Tela do Swagger com exemplos de requisição e resposta |
| CS08 | Erros tratados | Nenhum erro sem tratamento; respostas padronizadas com código HTTP e mensagem | Testes de entradas inválidas na API |
| CS09 | Ambiente reproduzível | Banco sobe com um comando (docker compose up) | Seguir o README em uma máquina limpa |
| CS10 | Satisfação na demonstração | Avaliação positiva do professor | Apresentação para a turma |

## 8. Premissas, Restrições e Glossário

**Premissas**

- O usuário tem acesso à internet e a um navegador atualizado.
- Cada usuário gerencia apenas tarefas individuais; não há trabalho em equipe nesta versão.
- O sistema será executado localmente para a demonstração, com o banco de dados em container Docker.

**Restrições**

- Projeto desenvolvido por uma única pessoa, dentro do prazo da disciplina.
- Backend com API REST, preferencialmente em C# com .NET, usando um ORM (Entity Framework Core).
- Banco de dados em container Docker (PostgreSQL previsto).
- Documentação da API com Swagger; mínimo de 5 testes automatizados.
- Código em repositório próprio no GitHub, com README.

**Glossário**

| Termo | Significado |
| --- | --- |
| API REST | Interface que expõe as funções do sistema por requisições HTTP |
| BRD | Business Requirements Document: documento de requisitos de negócio |
| CRUD | Create, Read, Update, Delete: criar, ler, atualizar e excluir |
| ERS / SRS | Especificação de Requisitos de Software |
| Hash | Transformação irreversível da senha antes de salvá-la |
| JWT | JSON Web Token: token que comprova que o usuário fez login |
| ORM | Ferramenta que mapeia classes do código para tabelas do banco |
| Tarefa atrasada | Tarefa com vencimento no passado e status diferente de Concluída |
