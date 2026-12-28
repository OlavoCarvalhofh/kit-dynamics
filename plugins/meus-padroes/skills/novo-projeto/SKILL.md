---
name: novo-projeto
description: Entrevista de início de projeto ou demanda grande em Dynamics 365, Dataverse, Power Platform ou Power BI, antes de escrever qualquer código. Use quando o usuário disser que vai começar um projeto, uma solução ou uma funcionalidade nova, ou pedir um "grill" de projeto.
---

# Novo projeto

Chame a ferramenta Skill duas vezes: `mattpocock-skills:grilling` e `mattpocock-skills:domain-modeling`. Conduza tudo no idioma em que o usuário escreve. Se elas não estiverem instaladas, avise e entreviste do mesmo jeito: rodadas de perguntas numeradas, cada uma com a resposta que você recomenda.

Antes da primeira rodada, leia `CLAUDE.md`, `GLOSSARY.md`, `docs/` e a solução exportada, se existirem. Não pergunte o que já está escrito ali.

## Temas a cobrir

Pule os que não se aplicam e diga quais pulou. Não crie nem altere nada em um ambiente durante a entrevista.

1. **Problema:** quem sofre com ele hoje, como resolve sem o sistema, como saberemos que deu certo, o que fica fora do escopo.
2. **Padrão ou sob medida:** o que o Dynamics já faz sozinho. Só parta para código depois de descartar configuração, business rule e fluxo.
3. **Dados:** tabelas padrão ou novas, relacionamentos, chaves, volume, origem, migração, dados pessoais (LGPD).
4. **Onde fica cada regra:** business rule, JavaScript, plugin síncrono ou assíncrono, Power Automate. Para cada regra: precisa bloquear o salvamento? Precisa valer também para importação e API? Para escolher, use a skill `meus-padroes:arquiteto`.
5. **Segurança:** funções, unidades de negócio, times, acesso por coluna.
6. **Integrações:** quem chama quem, autenticação, o que acontece quando o outro lado cai, reprocessamento e duplicidade.
7. **Interface:** app model-driven, canvas, PCF ou Power Pages, e por quê.
8. **ALM:** publisher e prefixo, solução, ambientes, gerenciada ou não, variáveis de ambiente, referências de conexão, quem publica.
9. **Licenças e limites:** conectores premium, limites de API, delegação.
10. **Testes e entrega:** quem homologa, com quais dados, como desfazer.
11. **Relatórios:** quais decisões dependem do Power BI e com que atualização.

## Ao terminar

Quando o usuário confirmar que o entendimento está fechado, grave `docs/projeto.md` com: problema, escopo, fora do escopo, decisões com o motivo, riscos e perguntas que dependem de outra pessoa (com o nome de quem responde). Acrescente ao `CLAUDE.md` um link para esse arquivo. Só depois proponha a primeira entrega.
