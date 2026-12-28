<p align="center">
  <img src="./assets/banner.en.png" alt="Kit Dynamics: Claude Code skills for Dynamics 365 and Power Platform developers, by Olavo Carvalho" width="720">
</p>

<p align="center">
  <a href="./README.md">Português</a> | <strong>English</strong>
</p>

# Kit Dynamics: Claude Code skills for Dynamics 365 and Power Platform

**Skills for people who build on Dynamics 365 and Power Platform with Claude Code.**

Install once, use in every project. No copying folders, no hunting for that old prompt.

The catalog brings three things together:

- **Platform knowledge**, from Microsoft's official plugins
- **Engineering method**, from [Matt Pocock's](https://github.com/mattpocock/skills) skills
- **Dynamics decisions and practice**, from the skills written for this kit

Third-party plugins are not copied here. The catalog points to their original repositories, so new versions come straight from their maintainers.

> [!NOTE]
> The kit's own skills are written in Portuguese. Claude reads them and answers in the language you write in.

## Installation

**1. Add the catalog and install the kit**

```bash
claude plugin marketplace add OlavoCarvalhofh/kit-dynamics
claude plugin install kit-dynamics@olavo-skills
```

**2. Turn on automatic updates**

In Claude Code: `/plugin` > **Marketplaces** > `olavo-skills` > enable auto-update.

**3. Start a project**

```
/meus-padroes:novo-projeto
```

<details>
<summary><strong>Requirements and common problems</strong></summary>

<br>

- **Git:** must be installed, because Claude Code uses it to download the catalog.
- **SSH error during install:** set the environment variable `CLAUDE_CODE_PLUGIN_PREFER_HTTPS=1`.
- **Tools:** Node.js 20 or later, [Power Platform CLI](https://learn.microsoft.com/power-platform/developer/cli/introduction) (`pac`) and the .NET 10 SDK, used by the C# language server.
- **Duplicate plugin:** if you already had one of them from another marketplace, uninstall the old copy.
- **Skill not showing up:** run `/reload-plugins` or open a new session.
- **Don't disable a single plugin from the kit:** `kit-dynamics` depends on all of them and stops loading.

</details>

## Why these skills exist

### 1. Claude built it, but it wasn't what you meant

**The problem.** You describe the request in two lines, Claude fills in the gaps on its own, and you only notice the difference in user testing.

**The fix** is to be interviewed before any code is written. [`novo-projeto`](./plugins/meus-padroes/skills/novo-projeto/SKILL.md) ("new project") asks in rounds, always with a recommended answer, about what usually goes wrong in Dynamics: what the standard product already covers, security, integrations, ALM, licensing and testing. The decisions end up in `docs/projeto.md`.

For a one-off idea, use `/mattpocock-skills:grill-me`.

### 2. It works, but it's in the wrong place

**The problem.** The flow that should have been a plug-in. The plug-in that calls a slow API and blocks the save. The script that validates on screen and lets the import through.

**The fix** is to decide first, with clear criteria. [`arquiteto`](./plugins/meus-padroes/skills/arquiteto/SKILL.md) ("architect") recommends one option, explains why, and says what would change its mind:

```
/meus-padroes:arquiteto every new record has to check an external API.
Power Automate or Azure Functions?
```

| If you need to | Start with |
|---|---|
| Block the save | Synchronous plug-in |
| Handle approvals, notify people, connect services | Power Automate |
| Run custom code, high volume or spikes | Azure Functions |
| Guarantee delivery between systems | Service Bus, with a consumer |

### 3. The code compiles, but breaks in Dataverse

**The problem.** Infinite loops, a column missing from `Target`, deprecated `Xrm.Page`, a plug-in in modern .NET that Dataverse won't accept.

**The fix** is to work with the platform's rules at hand. [`plugin-dataverse`](./plugins/meus-padroes/skills/plugin-dataverse/SKILL.md) and [`javascript-forms`](./plugins/meus-padroes/skills/javascript-forms/SKILL.md) include code templates, a registration table and a symptom guide. They also explain the reason behind each choice.

For a hard bug, combine them with `/mattpocock-skills:diagnosing-bugs`.

## From request to delivery

```mermaid
flowchart LR
    A[novo-projeto] --> B[arquiteto]
    B --> C[to-spec]
    C --> D[to-tickets]
    D --> E[implement]
    E --> F[code-review]
```

1. **`/meus-padroes:novo-projeto`** settles what is being built.
2. **`/meus-padroes:arquiteto`** decides where each part belongs.
3. **`/mattpocock-skills:to-spec`** and **`to-tickets`** turn it into a spec and tasks.
4. **`/mattpocock-skills:implement`** builds it and finishes with the review.

> [!TIP]
> Run `/mattpocock-skills:setup-matt-pocock-skills` once per repository, before step 3. To use Azure Boards, choose "Other" and describe your workflow.

> [!WARNING]
> `implement` commits to the current branch. Create a branch first.

## Reference

### The kit's own skills: `meus-padroes`

Claude uses them when the subject comes up, or you can call them by name.

#### [novo-projeto](./plugins/meus-padroes/skills/novo-projeto/SKILL.md)

Interviews you before any code is written. It asks in rounds, each question with a recommended answer, until no decision is left open.

- **When to use it:** You are starting a project, a solution or a large request.
- **What you get:** `docs/projeto.md` with scope, decisions, risks and open questions, plus a project glossary.

```
/meus-padroes:novo-projeto contract management with approvals and expiry alerts
```

#### [arquiteto](./plugins/meus-padroes/skills/arquiteto/SKILL.md)

Picks out the decisions hidden in your text and recommends a technology for each. It weighs volume, failure, licensing and who will maintain it.

- **When to use it:** You are torn between Power Automate, Azure Functions, a plug-in or something else, or want a design reviewed.
- **What you get:** The verdict first, then the reason, what would change it, and the risks.

```
/meus-padroes:arquiteto import 200 thousand records a night from a legacy system
```

#### [plugin-dataverse](./plugins/meus-padroes/skills/plugin-dataverse/SKILL.md)

Writes C# plug-ins by the Dataverse rules: right stage, images, filtering columns, error handling and loop protection.

- **When to use it:** You need to validate, calculate or block something on the server, or have a plug-in that fails or runs slowly.
- **What you get:** Code, a step registration table, test cases, and how to publish and roll back.

```
/meus-padroes:plugin-dataverse block an end date earlier than the start date
```

#### [javascript-forms](./plugins/meus-padroes/skills/javascript-forms/SKILL.md)

Writes form scripts with the current Client API, without `Xrm.Page` and without touching the page HTML.

- **When to use it:** You want to show, hide, fill in or validate a field on screen and a business rule is not enough.
- **What you get:** Code, a table of events to register, and what to test.

```
/meus-padroes:javascript-forms fill in the email when a contact is chosen
```

#### [azure-boards](./plugins/meus-padroes/skills/azure-boards/SKILL.md)

Finds, creates and updates Azure Boards work items. It looks for duplicates and shows you the item before creating it.

- **When to use it:** You want to open a task or bug, see what is assigned to you, or write acceptance criteria.
- **What you get:** A work item with a description, Given / When / Then criteria and a link to its parent.

```
/meus-padroes:azure-boards open a bug: the form does not save without a phone number
```

### Included in the kit

| Plugin | What for | Source |
|---|---|---|
| `dataverse` | Tables, data, queries, solutions and security | [Microsoft](https://github.com/microsoft/Dataverse-skills) |
| `model-apps` | Model-driven apps and generative pages | [Microsoft](https://github.com/microsoft/power-platform-skills) |
| `pcf` | PCF components | [Microsoft](https://github.com/microsoft/power-platform-skills) |
| `power-automate` | Create, debug and manage flows | [Microsoft](https://github.com/microsoft/power-platform-skills) |
| `powerbi-authoring` | Semantic models, DAX and reports | [Microsoft](https://github.com/microsoft/skills-for-fabric) |
| `dotnet` | C# refactoring and build problems | [.NET](https://github.com/dotnet/skills) |
| `mattpocock-skills` | Interviewing, specs, TDD, debugging and review | [Matt Pocock](https://github.com/mattpocock/skills) |

#### Every skill in the kit

Click to expand. To call one: `/plugin:skill`, as in `/dataverse:dv-connect`.

<details>
<summary><strong>dataverse</strong>: Data and structure (10 skills)</summary>

<br>

| Skill | What it does |
|---|---|
| `dv-connect` | Installs the tools, signs in and connects to the environment. Start here. |
| `dv-overview` | General context and safety rules. Claude reads it before the others. |
| `dv-metadata` | Creates and changes tables, columns, relationships, forms and views. |
| `dv-data` | Creates, updates, deletes and imports records, including in bulk or from CSV. |
| `dv-query` | Reads, filters, groups and analyzes records. |
| `dv-solution` | Creates, exports and imports solutions, and moves them between environments. |
| `dv-security` | Security roles, users, application users and business units. |
| `dv-admin` | Bulk delete, retention, auditing and environment settings. |
| `erp-xpp` | X++ development for Finance and Operations. |
| `erp-sql` | Temporary SQL reads in Finance and Operations development environments. |

</details>

<details>
<summary><strong>power-automate</strong>: Flows (11 skills)</summary>

<br>

| Skill | What it does |
|---|---|
| `setup` | Installs the prerequisites. Run it first. |
| `create-flow` | Creates a flow with you, step by step. |
| `build-flow` | Builds the whole flow from a description. |
| `browse-flows` | Lists environments and flows. |
| `manage-flows` | Edits, publishes, tests and deletes flows, and produces inventories. |
| `debug-flow` | Finds out why a run failed. |
| `diagnose-flow` | Investigates one specific run in depth. |
| `manage-desktop-flows` | Desktop flows (RPA) and machine groups. |
| `route-environments` | Explains which environment makers are routed to. |
| `telemetry` | Turns usage data collection on or off. |
| `report-issue` | Reports a plugin problem to Microsoft. |

</details>

<details>
<summary><strong>model-apps</strong>: Model-driven apps (4 skills)</summary>

<br>

| Skill | What it does |
|---|---|
| `app-builder` | Builds a model-driven app from a description: tables, forms, views, rules and navigation. |
| `genpage` | Creates and updates generative pages in React and Fluent UI. |
| `telemetry` | Turns usage data collection on or off. |
| `report-issue` | Reports a plugin problem to Microsoft. |

</details>

<details>
<summary><strong>pcf</strong>: Screen components (3 skills)</summary>

<br>

| Skill | What it does |
|---|---|
| `pcf` | Creates, tests, upgrades and deploys field and dataset PCF components. |
| `telemetry` | Turns usage data collection on or off. |
| `report-issue` | Reports a plugin problem to Microsoft. |

</details>

<details>
<summary><strong>powerbi-authoring</strong>: Models and reports (2 skills)</summary>

<br>

| Skill | What it does |
|---|---|
| `semantic-model-authoring` | Creates and reviews semantic models: DAX measures, relationships, permissions and deployment. |
| `powerbi-report-cli` | Plans, builds, previews and publishes reports, with advice on visuals. |

</details>

<details>
<summary><strong>dotnet</strong>: C# and builds (5 skills)</summary>

<br>

| Skill | What it does |
|---|---|
| `csharp-expert` | Identifies the kind of task and routes it to the right skill. |
| `csharp-refactoring` | Restructures code without changing its behavior. |
| `dotnet-breaking-changes` | Warns when a change could break whoever uses your code. |
| `msbuild` | Solves build, restore and NuGet errors. |
| `setup-local-sdk` | Installs an SDK version for the project only. |

</details>

<details>
<summary><strong>mattpocock-skills</strong>: Working method (27 skills)</summary>

<br>

Those marked ✋ only run when you call them.

| Skill | What it does |
|---|---|
| `ask-matt` ✋ | Not sure which one to use? It tells you. |
| `grill-me` ✋ | Interviews you about an idea or plan. |
| `grill-with-docs` ✋ | The same interview, recording a glossary and decisions. |
| `grilling` | The interview method the others rely on. |
| `domain-modeling` | Pins down project terms and records important decisions. |
| `to-spec` ✋ | Turns the conversation into a spec. |
| `to-tickets` ✋ | Breaks the spec into tasks with dependencies. |
| `implement` ✋ | Builds what is in the spec or tasks. |
| `implement-spec` ✋ | Builds the whole spec, with several tasks in parallel. |
| `wayfinder` ✋ | Plans work too big for a single session. |
| `triage` ✋ | Sorts out the issue queue. |
| `prototype` | Builds a throwaway prototype to answer a question. |
| `research` | Researches trusted sources and saves the findings. |
| `tdd` | Develops with the test written first. |
| `diagnosing-bugs` | Investigates hard bugs methodically, from reproduction to test. |
| `code-review` | Reviews against the project standards and against what was asked. |
| `codebase-design` | Helps design modules that are simple to use. |
| `improve-codebase-architecture` ✋ | Shows where the code structure can improve. |
| `pr` | Writes the pull request description. |
| `retro` ✋ | Suggests improvements after a session. |
| `wizard` | Generates an interactive walkthrough for manual steps. |
| `handoff` ✋ | Summarizes the conversation so another session can continue. |
| `teach` ✋ | Teaches a subject over several sessions. |
| `to-questionnaire` ✋ | Builds a questionnaire for the person who has the answer. |
| `wait-what` ✋ | Did not get the answer? It explains again. |
| `writing-for-agents` | Helps write skills and `CLAUDE.md`. |
| `setup-matt-pocock-skills` ✋ | Sets up the repository for the task skills. |

</details>

### Optional

Install only when you need them: `claude plugin install NAME@olavo-skills`

| Plugin | When |
|---|---|
| `dotnet-test` | C# projects with automated tests |
| `canvas-apps` | Canvas apps. Runs a `dotnet` command on every message |
| `powercat-canvas-apps` | Canvas app performance analysis |
| `code-apps-preview` | Power Apps code apps, in preview |
| `power-pages` | Power Pages sites |
| `powercat-dataverse` | OData and FetchXML queries |
| `powercat-overflow` | Review of the flows in a solution `.zip` |
| `powercat-architecture-advisor` | Full solution design, with a report |

<details>
<summary><strong>Connect Azure DevOps</strong></summary>

<br>

This is an MCP server, not a skill. Replace `ORGANIZATION` with yours:

```bash
claude mcp add --scope user --transport stdio azure-devops -- npx -y @azure-devops/mcp ORGANIZATION
```

</details>

## Take care

- **Live environments:** the Dataverse and Power Automate skills change the real environment. Connect a development one first.
- **Telemetry:** `model-apps`, `pcf`, `power-automate` and `power-pages` send usage data to Microsoft by default, which can include organization and tenant IDs. To turn it off, run `/power-automate:telemetry off`, and do the same for the others.
- **.NET version for plug-ins:** Dataverse accepts [.NET Framework 4.6.2 through 4.8](https://learn.microsoft.com/power-apps/developer/data-platform/supported-customizations). Note this in the project's `CLAUDE.md`, so nothing gets migrated to .NET 8 or later.
- **Client data:** client business rules, data and credentials don't belong in this repository.

## Create a new skill

1. Create `plugins/meus-padroes/skills/skill-name/SKILL.md`.
2. In the `description`, say what it does and **when to use it**. Claude decides based on that.
3. Keep it short. Long details go in `references/`, read only when needed.
4. Run `claude plugin validate .` and push.

Don't set `version` in `plugin.json`. Without it, every commit already counts as an update.

## Contributing

Found a mistake, or have a rule you learned the hard way? Open an issue or a pull request, in Portuguese or English. Real examples, without client data, help a lot.

## License and credits

The kit's own skills (`meus-padroes`) use the [MIT license](./LICENSE): you can use, adapt and share them.

This README's format was inspired by [mattpocock/skills](https://github.com/mattpocock/skills). Each third-party plugin follows the license of its source repository. This catalog is not an official Microsoft or Anthropic project.
