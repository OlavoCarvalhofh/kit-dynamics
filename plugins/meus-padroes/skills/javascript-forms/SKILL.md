---
name: javascript-forms
description: Escreve, revisa e depura JavaScript de formulário em apps model-driven do Dynamics 365 (Client API, formContext, OnLoad, OnChange, OnSave, Xrm.WebApi, botões da command bar). Use quando o usuário pedir script de formulário ou web resource, quiser mostrar, esconder, preencher ou validar campo na tela, ou tiver erro de script no Dynamics.
---

# JavaScript de formulário

Explique em uma frase o porquê de cada escolha importante. O usuário aprende com isso.

## Antes de escrever

1. **Business rule resolve?** Mostrar, esconder, exigir ou preencher campo simples não precisa de código.
2. **A regra pode ser furada?** Script de tela não vale para importação, API, fluxo nem outro app. Se é regra de negócio, a garantia fica no servidor (`meus-padroes:plugin-dataverse`), e o script só melhora a experiência.
3. Confirme nomes lógicos, formulário e evento. Siga o namespace e o estilo dos scripts que já existem.

## Regras do código

- **`executionContext.getFormContext()`** sempre. `Xrm.Page` está obsoleto. No registro do evento, marque "Pass execution context as first parameter".
- **Nada de mexer no HTML:** sem `document.getElementById`, jQuery ou `window.top` no formulário. Quebra em atualização.
- **Um namespace por projeto.** Nenhuma função solta no global.
- **Campo pode não estar no formulário:** `getAttribute` e `getControl` devolvem `null`. Trate.
- **Lookup** é uma lista: `valor[0].id`, com chaves `{}` a remover antes de usar na Web API.
- **`setValue` não dispara OnChange.** Se precisar, chame `fireOnChange()`, com cuidado para não criar loop.
- **Chamadas sempre assíncronas:** `Xrm.WebApi` com `await`. `XMLHttpRequest` síncrono trava a tela.
- **Consulta:** sempre com `$select`. Escape valor digitado: aspas simples viram duas, e use `encodeURIComponent`.
- **Erro:** mostre mensagem clara, no idioma dos usuários do sistema, e registre o detalhe no console, sem dado pessoal.
- **Evite resposta atrasada:** ao voltar de uma chamada, confira se o valor do campo ainda é o que você consultou.

## OnSave

- `preventDefault()` precisa ser chamado antes de qualquer `await`.
- Para esperar uma consulta antes de salvar, ligue "Async onSave handler" nas configurações do app e devolva a Promise. Para que erro, Promise rejeitada ou tempo esgotado cancelem o salvamento, chame `executionContext.getEventArgs().preventDefaultOnError()` no início da função.
- Cada Promise tem 10 segundos. Só desligue esse limite para caixa de confirmação.
- Validação que não pode falhar vai para o plugin.

## Entrega

Parta de `modelos/formulario.js` se o projeto não tiver padrão próprio. Entregue:

1. O código
2. A tabela de registro: formulário, evento, coluna, função, com contexto de execução marcado
3. O que testar: criação, edição, registro somente leitura, campo vazio e celular, se usarem

## Depurar

| Sintoma | Suspeita |
|---|---|
| "getFormContext is not a function" | Contexto de execução não marcado no evento |
| Mudança não aparece | Web resource não publicado ou cache do navegador |
| "Cannot read properties of null" | Campo fora do formulário |
| Funciona no navegador e não no celular | API do navegador que o app não tem |
| Função não encontrada | Nome sem o namespace, ou biblioteca não adicionada ao formulário |

Para testar em desenvolvimento sem publicar a cada mudança, sirva o arquivo local com o Fiddler ou com as substituições locais do navegador.

## Fontes

- https://learn.microsoft.com/power-apps/developer/model-driven-apps/client-scripting
- https://learn.microsoft.com/power-apps/developer/model-driven-apps/clientapi/reference/events/form-onsave
