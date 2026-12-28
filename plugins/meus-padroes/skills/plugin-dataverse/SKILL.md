---
name: plugin-dataverse
description: Escreve, revisa, registra, depura e testa plugins C# do Dataverse e Dynamics 365 (IPlugin, passos, pre e post images, Custom API). Use quando o usuário pedir um plugin, quiser validar ou calcular algo no servidor ao criar, alterar ou excluir registro, ou tiver erro, lentidão ou loop em plugin existente.
---

# Plugin do Dataverse

Explique em uma frase o porquê de cada escolha importante (etapa, modo, imagem). O usuário está se aprofundando em C# e aprende com isso.

## Antes de escrever

1. **Precisa ser plugin?** Se uma business rule, coluna calculada ou fluxo resolve, diga. Na dúvida, use `meus-padroes:arquiteto`.
2. **Defina o passo:** mensagem, tabela, etapa, modo, colunas de filtro, imagens, usuário de execução. Mostre em uma tabela e confirme antes de codificar.
3. **Olhe o projeto:** siga a classe base, os nomes, o prefixo e a versão do framework que já existem. Confirme nomes lógicos na solução ou no ambiente. Nunca invente nome de coluna.

## Escolher a etapa

| Preciso de | Etapa | Modo |
|---|---|---|
| Recusar a operação | PreValidation | Síncrono |
| Preencher ou corrigir coluna do próprio registro | PreOperation | Síncrono |
| Mexer em outros registros, tudo ou nada | PostOperation | Síncrono |
| Trabalho que o usuário não precisa esperar | PostOperation | Assíncrono |

No PreOperation, altere o `Target` direto. Chamar `Update` no próprio registro no PostOperation dispara o evento de novo, e daí vêm os loops.

## Regras do código

- **.NET Framework 4.6.2 a 4.8.** Projeto novo: 4.8. Projeto existente: mantenha a versão até a troca ser testada. Nunca .NET 8, 9 ou 10. Use C# 7.3.
- **Sem estado:** nenhum campo de instância que mude. A mesma instância atende várias execuções. Configuração `readonly` recebida no construtor pode.
- **`Target` no Update só traz as colunas enviadas.** Use `Contains`. Para o valor anterior ou completo, use pre image com colunas escolhidas, não um `Retrieve` a mais.
- **Coluna enviada não quer dizer valor alterado.** Se importa, compare com a pre image.
- **Coluna presente com valor nulo** é o usuário limpando o campo. Trate separado de coluna ausente.
- **Erro para o usuário:** `InvalidPluginExecutionException` com mensagem clara, no idioma dos usuários do sistema. Detalhe técnico vai só para o `ITracingService`.
- **Consulta:** liste as colunas. `new ColumnSet(true)` não.
- **Sem** `ExecuteMultipleRequest`, `ExecuteTransactionRequest`, threads ou execução paralela.
- **HTTP externo:** evite em passo síncrono. Se for inevitável, defina timeout curto e `KeepAlive = false`.
- **Usuário:** `CreateOrganizationService(context.UserId)` respeita o usuário do passo. `null` roda como SYSTEM e ignora a segurança dele: só com motivo escrito em comentário.
- **Nada fixo:** GUID, URL e segredo não ficam no código. Use variável de ambiente do Dataverse.
- **Nunca** grave CPF ou outro dado pessoal no trace.

## Loop

A defesa certa é não provocar: PreOperation para o próprio registro, colunas de filtro no passo e atualizar só quando o valor mudou. `context.Depth > 1` é o último recurso, porque também bloqueia chamadas legítimas vindas de outro plugin ou fluxo.

## Entrega

Parta de `modelos/PluginBase.cs` e `modelos/ExemploValidacao.cs` se o projeto não tiver base própria. Entregue:

1. O código
2. A tabela de registro do passo
3. Os testes: caminho feliz, coluna ausente, valor nulo, valor inválido
4. Como publicar e como voltar atrás

Compile antes de dizer que está pronto. Se não puder compilar, diga.

Para registrar, publicar, depurar e testar, leia `references/registro-e-testes.md`. Não registre nem altere nada em um ambiente sem o usuário confirmar qual é.
