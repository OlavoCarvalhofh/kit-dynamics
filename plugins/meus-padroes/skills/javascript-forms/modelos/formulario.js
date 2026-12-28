"use strict";

// Troque Projeto, Exemplo e as colunas pelos nomes do seu projeto.
var Projeto = window.Projeto || {};

Projeto.Exemplo = (function () {
  const NOTIFICACAO = "projeto_exemplo";

  const valor = (form, coluna) => form.getAttribute(coluna)?.getValue() ?? null;

  const idDoLookup = (lookup) =>
    lookup?.[0]?.id ? lookup[0].id.replace(/[{}]/g, "").toLowerCase() : null;

  function avisar(form, mensagem, nivel) {
    form.ui.setFormNotification(mensagem, nivel || "ERROR", NOTIFICACAO);
  }

  /** OnLoad do formulário. */
  function aoCarregar(executionContext) {
    aoMudarPeriodo(executionContext);
  }

  /** OnChange de new_datainicio e new_datafim. O bloqueio definitivo fica no plugin. */
  function aoMudarPeriodo(executionContext) {
    const form = executionContext.getFormContext();
    const inicio = valor(form, "new_datainicio");
    const fim = valor(form, "new_datafim");
    const controle = form.getControl("new_datafim");
    if (!controle) return;

    if (inicio && fim && fim < inicio) {
      controle.setNotification("A data final não pode ser anterior à inicial.", NOTIFICACAO);
    } else {
      controle.clearNotification(NOTIFICACAO);
    }
  }

  /** OnChange de new_contatoid: copia o e-mail do contato. */
  async function aoMudarContato(executionContext) {
    const form = executionContext.getFormContext();
    const email = form.getAttribute("new_email");
    if (!email) return;

    form.ui.clearFormNotification(NOTIFICACAO);
    const id = idDoLookup(valor(form, "new_contatoid"));
    if (!id) {
      email.setValue(null);
      return;
    }

    try {
      const contato = await Xrm.WebApi.retrieveRecord("contact", id, "?$select=emailaddress1");
      // O usuário pode ter trocado o contato enquanto a consulta rodava.
      if (idDoLookup(valor(form, "new_contatoid")) !== id) return;
      email.setValue(contato.emailaddress1 ?? null);
    } catch (erro) {
      console.error("Projeto.Exemplo.aoMudarContato", erro.message);
      avisar(form, "Não foi possível buscar o e-mail do contato.", "WARNING");
    }
  }

  return { aoCarregar, aoMudarPeriodo, aoMudarContato };
})();

window.Projeto = Projeto;
