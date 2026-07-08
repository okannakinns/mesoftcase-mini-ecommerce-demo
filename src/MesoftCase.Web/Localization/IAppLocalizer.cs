using MesoftCase.Application.Common.Messages;
using MesoftCase.Application.Common.Results;

namespace MesoftCase.Web.Localization;

public interface IAppLocalizer
{
    string Get(MessageType key, params object[] args);

    string Get(Error error);
}
