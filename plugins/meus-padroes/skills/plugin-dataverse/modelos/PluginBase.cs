using System;
using Microsoft.Xrm.Sdk;

namespace Projeto.Plugins
{
    /// <summary>Base comum: monta os serviços, registra o trace e padroniza o erro.</summary>
    public abstract class PluginBase : IPlugin
    {
        public void Execute(IServiceProvider serviceProvider)
        {
            if (serviceProvider == null) throw new ArgumentNullException(nameof(serviceProvider));

            // Variável local, nunca campo da classe: a instância é compartilhada entre execuções.
            var local = new ContextoLocal(serviceProvider);
            local.Trace($"{GetType().Name}: {local.Contexto.MessageName} {local.Contexto.PrimaryEntityName}, etapa {local.Contexto.Stage}, depth {local.Contexto.Depth}");

            try
            {
                Executar(local);
            }
            catch (InvalidPluginExecutionException)
            {
                throw; // Mensagem já pensada para o usuário.
            }
            catch (Exception ex)
            {
                local.Trace(ex.ToString());
                throw new InvalidPluginExecutionException(
                    "Não foi possível concluir a operação. Tente de novo e, se continuar, avise o suporte.", ex);
            }
        }

        protected abstract void Executar(ContextoLocal local);
    }

    public sealed class ContextoLocal
    {
        private readonly ITracingService _trace;
        private readonly IOrganizationServiceFactory _fabrica;
        private IOrganizationService _servico;

        public ContextoLocal(IServiceProvider provider)
        {
            Contexto = (IPluginExecutionContext)provider.GetService(typeof(IPluginExecutionContext));
            _trace = (ITracingService)provider.GetService(typeof(ITracingService));
            _fabrica = (IOrganizationServiceFactory)provider.GetService(typeof(IOrganizationServiceFactory));
        }

        public IPluginExecutionContext Contexto { get; }

        /// <summary>Acesso ao Dataverse com as permissões do usuário do passo.</summary>
        public IOrganizationService Servico =>
            _servico ?? (_servico = _fabrica.CreateOrganizationService(Contexto.UserId));

        /// <summary>Registro enviado em Create e Update. No Update, só com as colunas enviadas.</summary>
        public Entity Target =>
            Contexto.InputParameters.Contains("Target") ? Contexto.InputParameters["Target"] as Entity : null;

        public Entity PreImage(string nome) =>
            Contexto.PreEntityImages.Contains(nome) ? Contexto.PreEntityImages[nome] : null;

        /// <summary>Valor que vai ficar gravado: o enviado agora ou, se não foi enviado, o anterior.</summary>
        public T ValorFinal<T>(string coluna, Entity preImage)
        {
            if (Target != null && Target.Contains(coluna)) return Target.GetAttributeValue<T>(coluna);
            return preImage == null ? default(T) : preImage.GetAttributeValue<T>(coluna);
        }

        public void Trace(string mensagem) => _trace?.Trace("{0}", mensagem);
    }
}
