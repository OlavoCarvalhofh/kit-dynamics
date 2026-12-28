# Limites que mudam decisões

Conferidos no Microsoft Learn em 27/12/2026. Reconfirme na página antes de decidir por eles.

## Power Automate
https://learn.microsoft.com/power-automate/limits-and-config

- Execução: até 30 dias, inclusive aprovações pendentes
- Chamada HTTP síncrona de saída: 120 segundos
- Ações por fluxo: 500
- Apply to each: 5.000 itens no perfil Low, 100.000 nos demais; paralelismo de 1 a 50 (padrão 1)
- Requisições em 24 h (limites de transição): 10.000 Low, 200.000 Medium, 500.000 High
- Histórico de execução: 30 dias. Se precisar de auditoria maior, grave em outro lugar

Conta rápida: execuções por dia × ações por execução (cada volta do loop conta) contra o limite do perfil.

## Azure Functions
https://learn.microsoft.com/azure/azure-functions/functions-scale

- Resposta a gatilho HTTP: no máximo 230 segundos em qualquer plano. Acima disso, Durable Functions ou fila
- Tempo de execução: Flex Consumption, Premium e Dedicated têm padrão de 30 min e sem teto; Consumption, 5 min com teto de 10
- App novo sem servidor: Flex Consumption. O Consumption é legado, e a versão Linux será desativada em 30/09/2028
- Rede privada (VNet): Flex Consumption, Premium e Dedicated sim; Consumption não

## Dataverse
https://learn.microsoft.com/power-apps/developer/data-platform/api-limits

- Por usuário e por servidor web, em janela de 5 minutos: 6.000 requisições e 20 minutos de tempo de execução; 52 ou mais chamadas simultâneas
- Ao estourar, a API devolve 429 com `Retry-After`. O cliente precisa respeitar
- Chamadas feitas por plugin não contam como requisição, mas o tempo delas soma ao da operação que o disparou
- Operação com seus plugins síncronos: 2 minutos no total. Meta recomendada por plugin: até 2 segundos. Fonte: https://learn.microsoft.com/power-apps/developer/data-platform/analyze-performance

## Licenças
https://learn.microsoft.com/power-platform/admin/power-automate-licensing/faqs

- Fluxo automatizado ou agendado usa a licença do dono; fluxo instantâneo usa a de quem aciona
- Fluxo premium usado por várias pessoas: todas com Premium, ou o fluxo com licença Process
- Fluxo no contexto de um app Dynamics 365 ou Power Apps pode ser coberto pela licença do app, se estiver associado a ele
- Valide sempre com quem cuida do contrato do cliente
