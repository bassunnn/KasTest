namespace ThreatGuard.Domain.Exceptions;

public sealed class ReputationServiceException : Exception
{
    public bool IsTimeout { get; }

    public ReputationServiceException(string message, bool isTimeout = false, Exception? innerException = null)
        : base(message, innerException)
    {
        IsTimeout = isTimeout;
    }
}
