using System.Globalization;
using MesoftCase.Application.Common.Messages;
using MesoftCase.Application.Common.Results;

namespace MesoftCase.Web.Localization;

public sealed class DictionaryAppLocalizer : IAppLocalizer
{
    public string Get(MessageType type, params object[] args)
    {
        return type.GetLanguage(CultureInfo.CurrentUICulture, args);
    }

    public string Get(Error error)
    {
        if (error == Error.None)
        {
            return string.Empty;
        }

        return error.MessageType == MessageType.None
            ? error.Message
            : error.MessageType.GetLanguage(CultureInfo.CurrentUICulture, error.MessageArgs.ToArray());
    }
}
