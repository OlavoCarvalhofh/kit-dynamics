---
name: azure-boards
description: Consulta, cria e atualiza itens do Azure Boards (User Story, Task, Bug, Feature) no Azure DevOps. Use quando o usuário pedir para abrir uma tarefa ou bug, ver o que está na sprint, mudar status ou escrever critérios de aceite.
---

# Azure Boards

Use as ferramentas do MCP do Azure DevOps se estiverem conectadas. Se não, use `az boards` (exige `az login` e a extensão `azure-devops`).

## Antes de criar

1. Confirme organização e projeto. Não presuma os da última sessão.
2. Descubra os tipos e campos do processo olhando um item existente. "User Story", "Product Backlog Item" e "Issue" mudam conforme o modelo do projeto.
3. Procure item parecido em aberto, para não duplicar.
4. Mostre título, tipo, descrição e item pai, e espere o usuário confirmar.

## O que escrever no item

- **Título:** ação e objeto, sem código interno. Ex.: "Validar CPF ao salvar o contato".
- **Descrição:** o problema e quem é afetado.
- **Critérios de aceite:** condições que dá para testar, em Dado / Quando / Então.
- **Bug:** passos para reproduzir, resultado esperado, resultado obtido e ambiente (dev, homologação, produção).
- **Dynamics:** cite a solução, a tabela e o nome lógico dos campos envolvidos.

## Comandos

```bash
az boards work-item show --id 123
az boards work-item create --type "Task" --title "..." --description "..."
az boards work-item update --id 123 --state "Active"
az boards work-item relation add --id 123 --relation-type parent --target-id 100
az boards query --wiql "SELECT [System.Id], [System.Title], [System.State] FROM WorkItems WHERE [System.AssignedTo] = @Me AND [System.State] <> 'Closed'"
```

## Cuidados

- Não feche, exclua nem reatribua itens sem pedido explícito.
- Não coloque dados pessoais de clientes ou consumidores no item.
- Para ligar um commit a um item no Azure Repos, use `#123` na mensagem. Com repositório no GitHub integrado ao Boards, use `AB#123`.
