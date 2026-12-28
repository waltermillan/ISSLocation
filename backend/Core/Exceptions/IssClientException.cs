namespace Core.Exceptions;

/// <summary>The external ISS API failed or returned something we cannot use.</summary>
public class IssClientException(string message, Exception? innerException = null)
    : Exception(message, innerException);
