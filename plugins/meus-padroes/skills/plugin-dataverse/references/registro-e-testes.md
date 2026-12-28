# Registro, depuração e testes

## Projeto novo

```
pac plugin init
```

Confira o `TargetFramework` gerado e ajuste para `net48` em projeto novo. Assembly registrado sozinho precisa ser assinado. Pacote NuGet de plugin, que permite levar dependências, não precisa.

## Registrar

`pac tool prt` abre o Plug-in Registration Tool. Em cada passo:

- **Filtering Attributes:** no Update, escolha só as colunas que importam. Sem filtro, roda em toda alteração. Não inclua a chave primária, que vem sempre.
- **Imagens:** só as colunas necessárias. Create não tem pre image, Delete não tem post image, e post image só existe em PostOperation.
- **Assíncrono:** só em PostOperation.
- **Secure configuration** não vai junto na exportação da solução. Prefira variável de ambiente.
- **Evite** plugin síncrono em `Retrieve` e `RetrieveMultiple`: deixa toda leitura mais lenta.

## Publicar

- Adicione à solução o assembly **e cada passo**. Os passos não entram sozinhos.
- Mudar só build ou revisão na versão do assembly atualiza no lugar. Mudar major ou minor cria outro assembly, e os passos continuam apontando para o antigo.
- Volta atrás: guarde a solução anterior ou desative o passo.

## Limites

- 2 minutos para a operação inteira, somando todos os plugins síncronos. Não é por plugin.
- Meta: até 2 segundos. Acima disso, considere assíncrono.
- Vai passar disso? Fila e Azure Functions.

## Depurar

1. Ligue o Plug-in Trace Log no ambiente de desenvolvimento. Em produção, use só "Exception" e por tempo curto.
2. Reproduza o erro e leia o trace: mensagem, etapa, `Depth`, `CorrelationId`.
3. Se precisar de passo a passo, use o Plug-in Profiler do PRT e repita a execução no Visual Studio.

| Sintoma | Suspeita |
|---|---|
| Não dispara | Passo desativado, coluna de filtro, tabela ou etapa errada, código não publicado |
| "The given key was not present" | Coluna ausente no `Target` ou nome da imagem diferente |
| `InvalidCastException` | Tipo errado: `OptionSetValue`, `Money`, `EntityReference`, ou `AliasedValue` em consulta com join |
| Loop infinito | Update do próprio registro no PostOperation |
| Timeout | HTTP externo, consulta em loop, plugins em cadeia |
| Funciona para o admin e não para o usuário | Permissão do usuário de execução |
| "Worker process crashed" | Exceção em outra thread, estouro de pilha ou memória |

## Testar

Separe a regra em classe própria, sem `IPlugin`, e teste sem Dataverse. Para o plugin completo, simule `IServiceProvider` com Moq ou use FakeXrmEasy, mas confira a licença do FakeXrmEasy antes: versões recentes têm restrição de uso comercial.

Siga o framework de teste que o projeto já usa.

## Fontes

- https://learn.microsoft.com/power-apps/developer/data-platform/register-plug-in
- https://learn.microsoft.com/power-apps/developer/data-platform/best-practices/business-logic/
- https://learn.microsoft.com/power-apps/developer/data-platform/analyze-performance
- https://learn.microsoft.com/power-apps/developer/data-platform/supported-customizations
