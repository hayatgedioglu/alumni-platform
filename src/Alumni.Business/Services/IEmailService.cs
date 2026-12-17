namespace Alumni.Business.Services;

public sealed record EmailSendResult(bool Success, string? ErrorMessage = null);

/// <summary>
/// E-posta gönderim servisi arayüzü.
/// </summary>
public interface IEmailService
{
    Task<EmailSendResult> SendAsync(string to, string subject, string htmlBody);
    Task<EmailSendResult> SendWelcomeEmailAsync(string to, string fullName, string role, string loginUrl);
    Task<EmailSendResult> SendPasswordResetEmailAsync(string to, string fullName, string resetUrl);
    Task<EmailSendResult> SendPasswordChangedEmailAsync(string to, string fullName, string loginUrl);
    Task<EmailSendResult> SendTestEmailAsync(string to, string triggeredByEmail);
}
