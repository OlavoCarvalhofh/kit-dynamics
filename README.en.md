<p align="center">
  <img src="./assets/banner.en.png" alt="Kit Dynamics: Claude Code skills for Dynamics 365 and Power Platform developers, by Olavo Carvalho" width="720">
</p>

<p align="center">
  <a href="./README.md">Português</a> | <strong>English</strong>
</p>

# Kit Dynamics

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

Claude uses them when the subject comes up, or you can call them with `/meus-padroes:name`.

- **[novo-projeto](./plugins/meus-padroes/skills/novo-projeto/SKILL.md)**: kickoff interview for a project or large request.
- **[arquiteto](./plugins/meus-padroes/skills/arquiteto/SKILL.md)**: chooses technology and reviews solution designs. Based on the areas of the retired PL-600 exam.
- **[plugin-dataverse](./plugins/meus-padroes/skills/plugin-dataverse/SKILL.md)**: writes, registers, debugs and tests C# plug-ins.
- **[javascript-forms](./plugins/meus-padroes/skills/javascript-forms/SKILL.md)**: form scripts with the Client API and Web API.
- **[azure-boards](./plugins/meus-padroes/skills/azure-boards/SKILL.md)**: finds, creates and updates Azure DevOps work items.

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
