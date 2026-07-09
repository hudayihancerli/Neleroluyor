using System.Net;

namespace NelerOluyor.Backend.Infrastructure.Exceptions;

public sealed class ConflictException : AppException
{
    public ConflictException(string message)
        : base(message, HttpStatusCode.Conflict)
    {
    }
}
