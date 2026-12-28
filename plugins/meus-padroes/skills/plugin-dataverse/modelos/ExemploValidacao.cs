using System;
using Microsoft.Xrm.Sdk;

namespace Projeto.Plugins
{
    /// <summary>
    /// Impede data final anterior à data inicial. Troque a tabela e as colunas pelas do projeto.
    /// Registro: Create e Update de new_exemplo, PreValidation, síncrono.
    /// Update: filtro em new_datainicio e new_datafim; pre image "PreImage" com as mesmas colunas.
    /// </summary>
    public sealed class ExemploValidacao : PluginBase
    {
        protected override void Executar(ContextoLocal local)
        {
            if (local.Target == null) return;

            var preImage = local.PreImage("PreImage");
            if (local.Contexto.MessageName == "Update" && preImage == null)
                throw new InvalidOperationException("Passo de Update sem a pre image \"PreImage\".");

            var inicio = local.ValorFinal<DateTime?>("new_datainicio", preImage);
            var fim = local.ValorFinal<DateTime?>("new_datafim", preImage);

            if (!PeriodoValido(inicio, fim))
                throw new InvalidPluginExecutionException("A data final não pode ser anterior à data inicial.");
        }

        /// <summary>Regra separada do plugin para testar sem Dataverse.</summary>
        public static bool PeriodoValido(DateTime? inicio, DateTime? fim) =>
            !inicio.HasValue || !fim.HasValue || fim.Value >= inicio.Value;
    }
}
