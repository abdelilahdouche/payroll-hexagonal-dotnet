namespace SmartNova.Application.Email;

/// <summary>The provider refused the message or could not be reached: the caller can retry later, nothing was sent.</summary>
public sealed class EmailDeliveryException(string message, Exception? inner = null) : Exception(message, inner);
