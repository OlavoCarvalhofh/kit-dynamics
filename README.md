<p align="center">
  <img src="./assets/banner.png" alt="Kit Dynamics: skills em português para Dynamics 365 e Power Platform no Claude Code, por Olavo Carvalho" width="720">
</p>

<p align="center">
  <strong>Português</strong> | <a href="./README.en.md">English</a>
</p>

# Kit Dynamics: skills de Dynamics 365 e Power Platform para Claude Code

**Skills para quem desenvolve em Dynamics 365 e Power Platform com o Claude Code.**

Instale uma vez e use em todos os projetos. Sem copiar pasta, sem procurar aquele prompt antigo.

O catálogo junta três coisas:

- **Conhecimento de plataforma**, com os plugins oficiais da Microsoft
- **Método de engenharia**, com as skills do [Matt Pocock](https://github.com/mattpocock/skills)
- **Decisão e prática de Dynamics**, com skills próprias em português

Os plugins de terceiros não estão copiados aqui. O catálogo aponta para os repositórios originais, então a versão nova chega direto de quem mantém.

## Instalação

**1. Adicione o catálogo e instale o kit**

```bash
claude plugin marketplace add OlavoCarvalhofh/kit-dynamics
claude plugin install kit-dynamics@olavo-skills
```

**2. Ligue a atualização automática**

No Claude Code: `/plugin` > **Marketplaces** > `olavo-skills` > ativar auto-update.

**3. Comece um projeto**

```
/meus-padroes:novo-projeto
```

<details>
<summary><strong>Requisitos e problemas comuns</strong></summary>

<br>

- **Git:** precisa estar instalado, porque o Claude Code usa ele para baixar o catálogo.
- **Erro de SSH ao instalar:** defina a variável de ambiente `CLAUDE_CODE_PLUGIN_PREFER_HTTPS=1`.
- **Ferramentas:** Node.js 20 ou mais novo, [Power Platform CLI](https://learn.microsoft.com/power-platform/developer/cli/introduction) (`pac`) e .NET 10 SDK, usado pelo servidor de linguagem C#.
- **Plugin duplicado:** se já tinha algum deles por outro marketplace, desinstale a cópia antiga.
- **Skill não aparece:** rode `/reload-plugins` ou abra uma sessão nova.
- **Não desative um plugin do kit sozinho:** o `kit-dynamics` depende de todos e para de carregar.

</details>

## Por que estas skills existem

### 1. O Claude fez, mas não era isso

**O problema.** Você descreve a demanda em duas linhas, o Claude preenche as lacunas sozinho, e a diferença só aparece na homologação.

**A solução** é ser entrevistado antes de sair código. A [`novo-projeto`](./plugins/meus-padroes/skills/novo-projeto/SKILL.md) pergunta em rodadas, sempre com uma resposta recomendada, sobre o que costuma dar problema em Dynamics: o que o padrão já resolve, segurança, integrações, ALM, licenças e testes. No fim, as decisões ficam em `docs/projeto.md`.

Para uma ideia avulsa, use `/mattpocock-skills:grill-me`.

### 2. Funciona, mas está no lugar errado

**O problema.** O fluxo que deveria ser plugin. O plugin que chama uma API lenta e trava o salvamento. O script que valida na tela e deixa a importação passar.

**A solução** é decidir antes, com critério. A [`arquiteto`](./plugins/meus-padroes/skills/arquiteto/SKILL.md) recomenda uma opção, explica o motivo e diz o que faria mudar de ideia:

```
/meus-padroes:arquiteto todo cadastro novo precisa consultar uma API externa.
Power Automate ou Azure Functions?
```

| Se você precisa de | Comece por |
|---|---|
| Impedir o salvamento | Plugin síncrono |
| Aprovação, aviso, ligar serviços com conector | Power Automate |
| Código próprio, volume alto ou pico | Azure Functions |
| Garantir entrega entre sistemas | Service Bus, com um consumidor |

### 3. O código compila, mas quebra no Dataverse

**O problema.** Loop infinito, coluna que não veio no `Target`, `Xrm.Page` obsoleto, plugin em .NET moderno que o Dataverse não aceita.

**A solução** é trabalhar com as regras da plataforma à mão. A [`plugin-dataverse`](./plugins/meus-padroes/skills/plugin-dataverse/SKILL.md) e a [`javascript-forms`](./plugins/meus-padroes/skills/javascript-forms/SKILL.md) trazem modelos de código, tabela de registro e um guia de sintomas. Elas também explicam o porquê de cada escolha.

Para um erro difícil, combine com `/mattpocock-skills:diagnosing-bugs`.

## Do pedido à entrega

```mermaid
flowchart LR
    A[novo-projeto] --> B[arquiteto]
    B --> C[to-spec]
    C --> D[to-tickets]
    D --> E[implement]
    E --> F[code-review]
```

1. **`/meus-padroes:novo-projeto`** fecha o entendimento.
2. **`/meus-padroes:arquiteto`** define onde fica cada parte.
3. **`/mattpocock-skills:to-spec`** e **`to-tickets`** viram especificação e tarefas.
4. **`/mattpocock-skills:implement`** constrói e termina com a revisão.

> [!TIP]
> Rode `/mattpocock-skills:setup-matt-pocock-skills` uma vez por repositório, antes do passo 3. Para usar o Azure Boards, escolha "Other" e descreva o fluxo.

> [!WARNING]
> O `implement` faz commit na branch atual. Crie uma branch antes.

## Referência

### Skills próprias: `meus-padroes`

O Claude usa sozinho quando o assunto aparece, ou você chama pelo nome.

#### [novo-projeto](./plugins/meus-padroes/skills/novo-projeto/SKILL.md)

Entrevista você antes de sair código. São rodadas de perguntas, cada uma com uma resposta recomendada, até não sobrar decisão em aberto.

- **Quando usar:** Vai começar um projeto, uma solução ou uma demanda grande.
- **O que você recebe:** `docs/projeto.md` com escopo, decisões, riscos e perguntas em aberto, mais um glossário do projeto.

```
/meus-padroes:novo-projeto controle de contratos com aprovação e aviso de vencimento
```

#### [arquiteto](./plugins/meus-padroes/skills/arquiteto/SKILL.md)

Separa as decisões que existem no seu texto e recomenda uma tecnologia para cada uma. Leva em conta volume, falha, licença e quem vai manter.

- **Quando usar:** Está em dúvida entre Power Automate, Azure Functions, plugin ou outra opção, ou quer revisar um desenho.
- **O que você recebe:** O veredito primeiro, depois o motivo, o que faria mudar de ideia e os riscos.

```
/meus-padroes:arquiteto importar 200 mil registros por noite de um sistema legado
```

#### [plugin-dataverse](./plugins/meus-padroes/skills/plugin-dataverse/SKILL.md)

Escreve plugin C# com as regras do Dataverse: etapa certa, imagens, colunas de filtro, tratamento de erro e proteção contra loop.

- **Quando usar:** Precisa validar, calcular ou bloquear algo no servidor, ou tem um plugin com erro ou lento.
- **O que você recebe:** Código, tabela de registro do passo, casos de teste e como publicar e voltar atrás.

```
/meus-padroes:plugin-dataverse impedir data final anterior à data inicial
```

#### [javascript-forms](./plugins/meus-padroes/skills/javascript-forms/SKILL.md)

Escreve script de formulário com a Client API atual, sem `Xrm.Page` e sem mexer no HTML da página.

- **Quando usar:** Quer mostrar, esconder, preencher ou validar campo na tela e a business rule não resolve.
- **O que você recebe:** Código, tabela de eventos para registrar e o que testar.

```
/meus-padroes:javascript-forms preencher o e-mail quando escolher o contato
```

#### [azure-boards](./plugins/meus-padroes/skills/azure-boards/SKILL.md)

Consulta, cria e atualiza itens do Azure Boards. Procura duplicados e mostra o item antes de criar.

- **Quando usar:** Quer abrir uma tarefa ou bug, ver o que está com você ou escrever critérios de aceite.
- **O que você recebe:** Item com descrição, critérios em Dado / Quando / Então e ligação com o item pai.

```
/meus-padroes:azure-boards abrir um bug: o formulário não salva sem telefone
```

### Incluídos no kit

| Plugin | Para quê | Origem |
|---|---|---|
| `dataverse` | Tabelas, dados, consultas, soluções e segurança | [Microsoft](https://github.com/microsoft/Dataverse-skills) |
| `model-apps` | Apps model-driven e páginas generativas | [Microsoft](https://github.com/microsoft/power-platform-skills) |
| `pcf` | Componentes PCF | [Microsoft](https://github.com/microsoft/power-platform-skills) |
| `power-automate` | Criar, depurar e gerenciar fluxos | [Microsoft](https://github.com/microsoft/power-platform-skills) |
| `powerbi-authoring` | Modelos semânticos, DAX e relatórios | [Microsoft](https://github.com/microsoft/skills-for-fabric) |
| `dotnet` | Refatoração de C# e problemas de build | [.NET](https://github.com/dotnet/skills) |
| `mattpocock-skills` | Entrevista, especificação, TDD, diagnóstico e revisão | [Matt Pocock](https://github.com/mattpocock/skills) |

#### Todas as skills do kit

Clique para abrir. Para chamar: `/plugin:skill`, como em `/dataverse:dv-connect`.

<details>
<summary><strong>dataverse</strong>: Dados e estrutura (10 skills)</summary>

<br>

| Skill | O que faz |
|---|---|
| `dv-connect` | Instala as ferramentas, autentica e conecta ao ambiente. Comece por ela. |
| `dv-overview` | Contexto geral e regras de segurança. O Claude lê antes das outras. |
| `dv-metadata` | Cria e altera tabelas, colunas, relacionamentos, formulários e views. |
| `dv-data` | Cria, altera, exclui e importa registros, inclusive em massa ou de CSV. |
| `dv-query` | Lê, filtra, agrupa e analisa registros. |
| `dv-solution` | Cria, exporta e importa soluções, e leva entre ambientes. |
| `dv-security` | Funções de segurança, usuários, usuários de aplicativo e unidades de negócio. |
| `dv-admin` | Exclusão em massa, retenção, auditoria e configurações do ambiente. |
| `erp-xpp` | Desenvolvimento X++ para Finance and Operations. |
| `erp-sql` | Leitura temporária por SQL em ambiente de desenvolvimento do Finance and Operations. |

</details>

<details>
<summary><strong>power-automate</strong>: Fluxos (11 skills)</summary>

<br>

| Skill | O que faz |
|---|---|
| `setup` | Instala os pré-requisitos. Rode primeiro. |
| `create-flow` | Cria um fluxo com você, passo a passo. |
| `build-flow` | Monta o fluxo inteiro a partir de uma descrição. |
| `browse-flows` | Lista ambientes e fluxos. |
| `manage-flows` | Edita, publica, testa e exclui fluxos, e gera inventário. |
| `debug-flow` | Descobre por que uma execução falhou. |
| `diagnose-flow` | Investiga a fundo uma execução específica. |
| `manage-desktop-flows` | Fluxos de desktop (RPA) e grupos de máquinas. |
| `route-environments` | Explica para qual ambiente os criadores são direcionados. |
| `telemetry` | Liga ou desliga o envio de dados de uso. |
| `report-issue` | Relata um problema do plugin à Microsoft. |

</details>

<details>
<summary><strong>model-apps</strong>: Apps model-driven (4 skills)</summary>

<br>

| Skill | O que faz |
|---|---|
| `app-builder` | Monta um app model-driven a partir da descrição: tabelas, formulários, views, regras e navegação. |
| `genpage` | Cria e atualiza páginas generativas em React e Fluent UI. |
| `telemetry` | Liga ou desliga o envio de dados de uso. |
| `report-issue` | Relata um problema do plugin à Microsoft. |

</details>

<details>
<summary><strong>pcf</strong>: Componentes de tela (3 skills)</summary>

<br>

| Skill | O que faz |
|---|---|
| `pcf` | Cria, testa, atualiza e publica componentes PCF de campo e de lista. |
| `telemetry` | Liga ou desliga o envio de dados de uso. |
| `report-issue` | Relata um problema do plugin à Microsoft. |

</details>

<details>
<summary><strong>powerbi-authoring</strong>: Modelos e relatórios (2 skills)</summary>

<br>

| Skill | O que faz |
|---|---|
| `semantic-model-authoring` | Cria e revisa modelos semânticos: medidas DAX, relacionamentos, permissões e publicação. |
| `powerbi-report-cli` | Planeja, monta, visualiza e publica relatórios, com sugestão de visuais. |

</details>

<details>
<summary><strong>dotnet</strong>: C# e build (5 skills)</summary>

<br>

| Skill | O que faz |
|---|---|
| `csharp-expert` | Identifica o tipo de tarefa e encaminha para a skill certa. |
| `csharp-refactoring` | Reorganiza o código sem mudar o comportamento. |
| `dotnet-breaking-changes` | Avisa quando uma mudança pode quebrar quem usa o seu código. |
| `msbuild` | Resolve erros de build, restore e NuGet. |
| `setup-local-sdk` | Instala uma versão do SDK só para o projeto. |

</details>

<details>
<summary><strong>mattpocock-skills</strong>: Método de trabalho (27 skills)</summary>

<br>

As marcadas com ✋ só rodam quando você chama.

| Skill | O que faz |
|---|---|
| `ask-matt` ✋ | Não sabe qual usar? Ela indica. |
| `grill-me` ✋ | Entrevista você sobre uma ideia ou plano. |
| `grill-with-docs` ✋ | A mesma entrevista, registrando glossário e decisões. |
| `grilling` | O método de entrevista que as outras usam. |
| `domain-modeling` | Define os termos do projeto e registra decisões importantes. |
| `to-spec` ✋ | Transforma a conversa em especificação. |
| `to-tickets` ✋ | Quebra a especificação em tarefas com dependências. |
| `implement` ✋ | Constrói o que está na especificação ou nas tarefas. |
| `implement-spec` ✋ | Constrói a especificação inteira, com várias tarefas em paralelo. |
| `wayfinder` ✋ | Planeja trabalho grande demais para uma sessão só. |
| `triage` ✋ | Organiza a fila de chamados. |
| `prototype` | Faz um protótipo descartável para tirar uma dúvida. |
| `research` | Pesquisa em fontes confiáveis e salva o resultado. |
| `tdd` | Desenvolve com o teste escrito antes. |
| `diagnosing-bugs` | Investiga erro difícil com método, da reprodução ao teste. |
| `code-review` | Revisa contra os padrões do projeto e contra o que foi pedido. |
| `codebase-design` | Ajuda a desenhar módulos simples de usar. |
| `improve-codebase-architecture` ✋ | Aponta onde a estrutura do código pode melhorar. |
| `pr` | Escreve a descrição do pull request. |
| `retro` ✋ | Sugere melhorias depois de uma sessão. |
| `wizard` | Gera um roteiro interativo para passos manuais. |
| `handoff` ✋ | Resume a conversa para outra sessão continuar. |
| `teach` ✋ | Ensina um assunto ao longo de várias sessões. |
| `to-questionnaire` ✋ | Monta um questionário para quem tem a resposta. |
| `wait-what` ✋ | Não entendeu a resposta? Ela explica de novo. |
| `writing-for-agents` | Ajuda a escrever skills e `CLAUDE.md`. |
| `setup-matt-pocock-skills` ✋ | Configura o repositório para as skills de tarefas. |

</details>

### Opcionais

Instale só quando precisar: `claude plugin install NOME@olavo-skills`

| Plugin | Quando |
|---|---|
| `dotnet-test` | Projeto com testes automatizados em C# |
| `canvas-apps` | Canvas Apps. Roda um comando `dotnet` a cada mensagem |
| `powercat-canvas-apps` | Análise de desempenho de Canvas Apps |
| `code-apps-preview` | Power Apps em código, em preview |
| `power-pages` | Sites Power Pages |
| `powercat-dataverse` | Consultas OData e FetchXML |
| `powercat-overflow` | Revisão dos fluxos de uma solução `.zip` |
| `powercat-architecture-advisor` | Desenho completo de solução, com relatório |

<details>
<summary><strong>Conectar o Azure DevOps</strong></summary>

<br>

É um servidor MCP, não uma skill. Troque `ORGANIZACAO` pela sua:

```bash
claude mcp add --scope user --transport stdio azure-devops -- npx -y @azure-devops/mcp ORGANIZACAO
```

</details>

## Cuidados

- **Ambiente real:** as skills de Dataverse e Power Automate alteram o ambiente de verdade. Conecte primeiro o de desenvolvimento.
- **Telemetria:** `model-apps`, `pcf`, `power-automate` e `power-pages` enviam dados de uso à Microsoft por padrão, o que pode incluir IDs da organização e do tenant. Para desligar: `/power-automate:telemetry off`, e o mesmo nos outros.
- **Versão do .NET em plugin:** o Dataverse aceita [.NET Framework de 4.6.2 a 4.8](https://learn.microsoft.com/power-apps/developer/data-platform/supported-customizations). Registre isso no `CLAUDE.md` do projeto, para nada ser migrado para .NET 8 ou mais novo.
- **Dados de cliente:** regras de negócio, dados e credenciais de cliente não entram neste repositório.

## Criar uma skill nova

1. Crie `plugins/meus-padroes/skills/nome-da-skill/SKILL.md`.
2. Na `description`, diga o que ela faz e **quando usar**. É por ela que o Claude decide.
3. Mantenha curta. Detalhe longo vai para `references/`, lido só quando precisar.
4. Rode `claude plugin validate .` e faça push.

Não coloque `version` no `plugin.json`. Sem ela, cada commit já conta como atualização.

## Contribuir

Achou um erro ou tem uma regra que aprendeu na prática? Abra uma issue ou um pull request. Exemplo real, sem dado de cliente, ajuda muito.

## Licença e créditos

As skills próprias (`meus-padroes`) usam a [licença MIT](./LICENSE): pode usar, adaptar e compartilhar.


Formato deste README inspirado no de [mattpocock/skills](https://github.com/mattpocock/skills). Cada plugin de terceiros segue a licença do seu repositório de origem. Este catálogo não é um projeto oficial da Microsoft nem da Anthropic.
