using MesoftCase.Application.Common.Messages;

namespace MesoftCase.Application.Common.Results;

public sealed class Error : IEquatable<Error>
{
    public static readonly Error None = new(string.Empty, MessageType.None, string.Empty);

    public Error(string code, MessageType messageType, params object[] messageArgs)
        : this(code, messageType, code, messageArgs)
    {
    }

    public Error(string code, MessageType messageType, string message, params object[] messageArgs)
    {
        Code = code;
        MessageType = messageType;
        Message = message;
        MessageArgs = messageArgs;
    }

    public string Code { get; }

    public MessageType MessageType { get; }

    public string Message { get; }

    public IReadOnlyList<object> MessageArgs { get; }

    public bool Equals(Error? other)
    {
        return other is not null &&
            Code == other.Code &&
            MessageType == other.MessageType &&
            Message == other.Message &&
            MessageArgs.SequenceEqual(other.MessageArgs);
    }

    public override bool Equals(object? obj)
    {
        return Equals(obj as Error);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(Code);
        hash.Add(MessageType);
        hash.Add(Message);

        foreach (var arg in MessageArgs)
        {
            hash.Add(arg);
        }

        return hash.ToHashCode();
    }

    public static bool operator ==(Error? left, Error? right)
    {
        return EqualityComparer<Error>.Default.Equals(left, right);
    }

    public static bool operator !=(Error? left, Error? right)
    {
        return !(left == right);
    }
}
