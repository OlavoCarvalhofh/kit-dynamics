# Onde fica a lógica

## Escolha rápida

| Situação | Opção |
|---|---|
| Mostrar, esconder ou exigir campo; regra simples | Business rule |
| Interação na tela que a business rule não faz | JavaScript no formulário |
| Validar ou calcular na mesma transação, para qualquer origem | Plugin síncrono |
| Lógica de dados do Dataverse, pesada, sem segurar o usuário | Plugin assíncrono |
| Operação de negócio reutilizável, chamada por app, fluxo ou sistema | Custom API com plugin |
| Aprovação, notificação, orquestração entre serviços com conector | Power Automate |
| Código próprio, biblioteca, transformação pesada, muito volume | Azure Functions |
| Orquestração de integração mantida por TI no Azure | Logic Apps |
| Absorver pico, garantir entrega, vários consumidores | Azure Service Bus, com um consumidor |
| Carga em massa ou sincronização periódica grande | Azure Data Factory ou dataflow |

JavaScript e business rule de formulário não protegem importação nem API. Regra que não pode ser furada fica no servidor.

## Power Automate ou Azure Functions

**Power Automate** quando:
- o trabalho é ligar serviços que já têm conector
- há aprovação ou espera de pessoas
- o volume é baixo ou médio e alguns segundos ou minutos de atraso não atrapalham
- quem mantém é funcional ou maker

**Azure Functions** quando:
- há algoritmo, biblioteca externa, arquivo pesado ou transformação complexa
- o volume é alto ou tem pico, ou cada chamada precisa ser rápida
- são necessários teste automatizado, versionamento e revisão de código
- o destino está em rede privada (confira o plano)
- existe equipe de desenvolvimento e assinatura Azure

**Sinais de que o fluxo virou código disfarçado:** loops aninhados, dezenas de variáveis, expressões longas, muitos "Apply to each" chamando o Dataverse linha a linha, tentativas de contornar limite. Leve essa parte para uma Function ou Custom API.

**Os dois juntos** costuma ser a melhor resposta: o fluxo cuida do processo (gatilho, aprovação, aviso) e chama a Function só para a parte difícil. Lembre que a chamada HTTP ou o conector personalizado pode exigir licença premium.

## Power Automate ou plugin

- Precisa impedir o salvamento ou desfazer tudo junto: **plugin síncrono**. Fluxo roda depois, fora da transação.
- Só mexe em dados do Dataverse e roda a cada gravação: **plugin**.
- Fala com Outlook, Teams, SharePoint ou aprovações: **fluxo**.
- Chamada a sistema externo dentro de plugin síncrono: evite. O usuário fica esperando, e a lentidão do outro lado vira erro no salvamento.

## Saindo do Dataverse

- **Webhook:** aceita etapa síncrona e assíncrona. Aguenta só o que o serviço de destino aguentar.
- **Service Bus:** só assíncrono, com fila. Prefira quando o volume é alto, quando há vários consumidores ou quando perder mensagem é grave.
- Padrão robusto: Dataverse → Service Bus → Function → sistema externo, com fila de mensagens mortas e alerta.
- Todo consumidor deve suportar receber a mesma mensagem duas vezes. Use chave alternativa e upsert.

## Interface

- **Model-driven:** processo sobre dados, muitas tabelas, segurança do Dataverse. É o ponto de partida.
- **Canvas:** tarefa específica, celular, layout próprio, várias fontes.
- **Página personalizada ou PCF:** falta um pedaço no model-driven. Não troque o app inteiro por isso.
- **Power Pages:** usuário externo.
