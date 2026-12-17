namespace Alumni.Business.Options;

/// <summary>
/// SMTP e-posta servisi ayarları (IOptions&lt;MailSettings&gt;).
/// Gerçek Username ve Password değerleri yalnızca dotnet user-secrets (veya ortam değişkenleri) ile sağlanır.
/// </summary>
public class MailSettings
{
    public const string SectionName = "MailSettings";

    public string Host { get; set; } = "sandbox.smtp.mailtrap.io";
    public int Port { get; set; } = 2525;
    public string Username { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string FromEmail { get; set; } = "noreply@alumni.local";
    public string FromName { get; set; } = "Alumni Platform";
}
