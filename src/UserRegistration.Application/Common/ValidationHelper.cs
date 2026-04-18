using System.Net.Mail;
using UserRegistration.Application.Exceptions;

namespace UserRegistration.Application.Common;

internal static class ValidationHelper
{
    public static string NormalizeRequired(string value, string errorMessage)
    {
        var normalizedValue = value?.Trim();

        if (string.IsNullOrWhiteSpace(normalizedValue))
        {
            throw new ValidationException(errorMessage);
        }

        return normalizedValue;
    }

    public static string NormalizeEmail(string value, string requiredMessage, string invalidMessage)
    {
        var normalizedValue = value?.Trim();

        if (string.IsNullOrWhiteSpace(normalizedValue))
        {
            throw new ValidationException(requiredMessage);
        }

        try
        {
            return new MailAddress(normalizedValue).Address.ToLowerInvariant();
        }
        catch (FormatException)
        {
            throw new ValidationException(invalidMessage);
        }
    }

    public static void ValidatePassword(string password, bool allowEmpty)
    {
        if (string.IsNullOrWhiteSpace(password))
        {
            if (allowEmpty)
            {
                return;
            }

            throw new ValidationException("La contrasena es obligatoria.");
        }

        if (password.Trim().Length < 8)
        {
            throw new ValidationException("La contrasena debe tener al menos 8 caracteres.");
        }
    }
}
