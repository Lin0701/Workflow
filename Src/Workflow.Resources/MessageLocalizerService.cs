using Microsoft.Extensions.Localization;
using System.Diagnostics.CodeAnalysis;

namespace Workflow.Resources
{
    public interface IMessageLocalizerService
    {
        string? GetString(string name);
        string? GetString(string name, params object[] arguments);
        string GetEnvName();
    }

    public sealed class MessageLocalizerService : IMessageLocalizerService
    {
        private readonly IStringLocalizer _localizer = null!;
        private readonly string _environmentName = null!;

        public MessageLocalizerService(IStringLocalizerFactory factory, string environmentName)
        {
            _environmentName = environmentName;

            var typeName = this.GetType().Namespace + $".{environmentName}Resource";
            var type = Type.GetType(typeName);

            if (type != null)
            {
                this._localizer = factory.Create(type);
            }

        }

        [return: NotNullIfNotNull(nameof(_localizer))]
        public string? GetString(string name)
        {
            if(this._localizer == null)
            {
                return name;
            }

            var localizedString = this._localizer[name];
            return localizedString;
        }

        [return: NotNullIfNotNull(nameof(_localizer))]
        public string? GetString(string name, params object[] arguments)
        {
            if (this._localizer == null)
            {
                return name;
            }

            var localizedString = this._localizer[name, arguments];
            return localizedString;
        }

        public string GetEnvName()
        {
            return this._environmentName;
        }
    }
}
