using System.Net;
using Alumni.Business.Options;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using MimeKit;

namespace Alumni.Business.Services;

/// <summary>
/// MailKit tabanlı SMTP e-posta gönderim servisi (Mailtrap uyumlu).
/// Gönderim hatalarında istisna fırlatarak uygulamayı çökertmez; hatayı loglar ve güvenli sonuç döner.
/// </summary>
public class SmtpEmailService : IEmailService
{
    private readonly MailSettings _settings;
    private readonly ILogger<SmtpEmailService> _logger;

    public SmtpEmailService(IOptions<MailSettings> options, ILogger<SmtpEmailService> logger)
    {
        _settings = options.Value;
        _logger = logger;
    }

    public async Task<EmailSendResult> SendAsync(string to, string subject, string htmlBody)
    {
        if (string.IsNullOrWhiteSpace(to))
            return new EmailSendResult(false, "Alıcı e-posta adresi boş olamaz.");

        if (string.IsNullOrWhiteSpace(_settings.Host) || _settings.Port <= 0)
        {
            _logger.LogWarning("Mail gönderilemedi: SMTP Host veya Port yapılandırılmamış.");
            return new EmailSendResult(false, "E-posta sunucusu (Host/Port) yapılandırılmamış.");
        }

        if (string.IsNullOrWhiteSpace(_settings.Username) || string.IsNullOrWhiteSpace(_settings.Password))
        {
            _logger.LogWarning("Mail gönderilemedi: SMTP kimlik bilgileri (User Secrets) eksik.");
            return new EmailSendResult(false, "SMTP kimlik bilgileri tanımlanmamış. Lütfen User Secrets yapılandırmasını kontrol edin.");
        }

        try
        {
            var message = new MimeMessage();
            message.From.Add(new MailboxAddress(_settings.FromName, _settings.FromEmail));
            message.To.Add(MailboxAddress.Parse(to.Trim()));
            message.Subject = subject;

            var bodyBuilder = new BodyBuilder
            {
                HtmlBody = htmlBody
            };
            message.Body = bodyBuilder.ToMessageBody();

            using var client = new SmtpClient();
            client.Timeout = 15000;

            await client.ConnectAsync(_settings.Host, _settings.Port, SecureSocketOptions.StartTlsWhenAvailable);
            await client.AuthenticateAsync(_settings.Username, _settings.Password);
            await client.SendAsync(message);
            await client.DisconnectAsync(true);

            _logger.LogInformation("E-posta başarıyla gönderildi. Alıcı: {Recipient}, Konu: {Subject}", to, subject);
            return new EmailSendResult(true);
        }
        catch (MailKit.Security.AuthenticationException ex)
        {
            _logger.LogError(ex, "SMTP kimlik doğrulaması başarısız oldu. Host: {Host}, Port: {Port}", _settings.Host, _settings.Port);
            return new EmailSendResult(false, "SMTP sunucusu kimlik doğrulamasını reddetti. Kullanıcı adı ve şifre ayarlarını kontrol edin.");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "E-posta gönderilirken hata oluştu. Alıcı: {Recipient}, Host: {Host}, Port: {Port}", to, _settings.Host, _settings.Port);
            return new EmailSendResult(false, $"E-posta gönderilemedi: {ex.GetType().Name} — SMTP sunucusuna erişim veya gönderim sırasında hata oluştu.");
        }
    }

    public Task<EmailSendResult> SendWelcomeEmailAsync(string to, string fullName, string role, string loginUrl)
    {
        var safeName = WebUtility.HtmlEncode(fullName);
        var safeRole = WebUtility.HtmlEncode(role);
        var subject = "Alumni Platform'a Hoş Geldiniz";

        var bodyContent = $@"
            <p style=""margin:0 0 16px;color:#0F172A;font-size:15px;line-height:1.65;"">
                Merhaba <strong>{safeName}</strong>,
            </p>
            <p style=""margin:0 0 16px;color:#475569;font-size:15px;line-height:1.65;"">
                Üniversite mezun, öğrenci, akademisyen ve işveren topluluğunu bir araya getiren <strong>Alumni Platform</strong> ailesine hoş geldiniz.
            </p>
            <div style=""background:#F1F5F9;border:1px solid #E2E8F0;border-radius:8px;padding:14px 16px;margin:0 0 20px;"">
                <div style=""font-size:12px;text-transform:uppercase;letter-spacing:0.05em;color:#64748B;font-weight:700;margin-bottom:4px;"">Hesap Özeti</div>
                <div style=""font-size:14px;color:#0F172A;""><strong>Atanan Rol:</strong> {safeRole}</div>
                <div style=""font-size:14px;color:#0F172A;margin-top:4px;""><strong>E-Posta:</strong> {WebUtility.HtmlEncode(to)}</div>
            </div>
            <p style=""margin:0 0 24px;color:#475569;font-size:15px;line-height:1.65;"">
                Hesabınızla güncel iş ve staj ilanlarına başvurabilir, başvurularınızı takip edebilir ve profilinizi güncelleyebilirsiniz.
            </p>";

        var html = BuildBrandedHtml(
            title: "Alumni Platform'a Hoş Geldiniz",
            preheader: "Hesabınız başarıyla oluşturuldu.",
            bodyHtml: bodyContent,
            ctaLabel: "Platforma Giriş Yap",
            ctaUrl: loginUrl);

        return SendAsync(to, subject, html);
    }

    public Task<EmailSendResult> SendPasswordResetEmailAsync(string to, string fullName, string resetUrl)
    {
        var safeName = WebUtility.HtmlEncode(fullName);
        var subject = "Şifre Sıfırlama Talebi — Alumni Platform";

        var bodyContent = $@"
            <p style=""margin:0 0 16px;color:#0F172A;font-size:15px;line-height:1.65;"">
                Merhaba <strong>{safeName}</strong>,
            </p>
            <p style=""margin:0 0 16px;color:#475569;font-size:15px;line-height:1.65;"">
                Alumni Platform hesabınız için bir şifre sıfırlama talebi aldık. Yeni şifrenizi belirlemek için aşağıdaki bağlantıya tıklayabilirsiniz.
            </p>
            <div style=""background:#FEF3C7;border:1px solid #FCD34D;border-radius:8px;padding:12px 16px;margin:0 0 20px;color:#92400E;font-size:13px;line-height:1.5;"">
                <strong>Güvenlik Notu:</strong> Bu bağlantı <strong>1 saat</strong> geçerlidir ve yalnızca <strong>tek sefer</strong> kullanılabilir. Talebi siz oluşturmadıysanız bu e-postayı güvenle yoksayabilirsiniz.
            </div>";

        var html = BuildBrandedHtml(
            title: "Şifrenizi Sıfırlayın",
            preheader: "1 saat geçerli tek kullanımlık şifre sıfırlama bağlantınız hazır.",
            bodyHtml: bodyContent,
            ctaLabel: "Şifremi Sıfırla",
            ctaUrl: resetUrl);

        return SendAsync(to, subject, html);
    }

    public Task<EmailSendResult> SendPasswordChangedEmailAsync(string to, string fullName, string loginUrl)
    {
        var safeName = WebUtility.HtmlEncode(fullName);
        var subject = "Şifreniz Değiştirildi — Alumni Platform";

        var bodyContent = $@"
            <p style=""margin:0 0 16px;color:#0F172A;font-size:15px;line-height:1.65;"">
                Merhaba <strong>{safeName}</strong>,
            </p>
            <p style=""margin:0 0 16px;color:#475569;font-size:15px;line-height:1.65;"">
                Alumni Platform hesabınızın şifresi <strong>{DateTime.UtcNow:dd.MM.yyyy HH:mm} UTC</strong> tarihinde başarıyla güncellendi.
            </p>
            <div style=""background:#DCFCE7;border:1px solid #86EFAC;border-radius:8px;padding:12px 16px;margin:0 0 20px;color:#14532D;font-size:13px;line-height:1.5;"">
                Yeni şifrenizle hemen oturum açabilirsiniz. Bu işlemi siz gerçekleştirmediyseniz lütfen sistem yöneticisiyle iletişime geçin.
            </div>";

        var html = BuildBrandedHtml(
            title: "Şifreniz Güncellendi",
            preheader: "Hesap şifreniz başarıyla değiştirildi.",
            bodyHtml: bodyContent,
            ctaLabel: "Giriş Sayfasına Git",
            ctaUrl: loginUrl);

        return SendAsync(to, subject, html);
    }

    public Task<EmailSendResult> SendTestEmailAsync(string to, string triggeredByEmail)
    {
        var safeAdmin = WebUtility.HtmlEncode(triggeredByEmail);
        var subject = "SMTP Bağlantı Testi — Alumni Platform";

        var bodyContent = $@"
            <p style=""margin:0 0 16px;color:#0F172A;font-size:15px;line-height:1.65;"">
                Bu e-posta, <strong>Alumni Platform Admin Paneli</strong> üzerinden SMTP e-posta yapılandırmasını doğrulamak amacıyla gönderilmiştir.
            </p>
            <div style=""background:#E0F2FE;border:1px solid #7DD3FC;border-radius:8px;padding:14px 16px;margin:0 0 20px;color:#0C4A6E;font-size:14px;line-height:1.6;"">
                <div><strong>Gönderen Yönetici:</strong> {safeAdmin}</div>
                <div><strong>Gönderim Zamanı:</strong> {DateTime.UtcNow:dd.MM.yyyy HH:mm:ss} UTC</div>
                <div><strong>Durum:</strong> MailKit SMTP bağlantısı aktif ve çalışıyor.</div>
            </div>";

        var html = BuildBrandedHtml(
            title: "E-Posta Servisi Testi Başarılı",
            preheader: "Alumni Platform SMTP test iletisi.",
            bodyHtml: bodyContent,
            ctaLabel: null,
            ctaUrl: null);

        return SendAsync(to, subject, html);
    }

    private static string BuildBrandedHtml(string title, string preheader, string bodyHtml, string? ctaLabel, string? ctaUrl)
    {
        var safeTitle = WebUtility.HtmlEncode(title);
        var safePreheader = WebUtility.HtmlEncode(preheader);
        var ctaBlock = !string.IsNullOrWhiteSpace(ctaLabel) && !string.IsNullOrWhiteSpace(ctaUrl)
            ? $@"
                <div style=""text-align:center;margin:24px 0 8px;"">
                    <a href=""{WebUtility.HtmlEncode(ctaUrl)}"" style=""display:inline-block;background-color:#14284B;color:#FFFFFF;text-decoration:none;font-weight:600;font-size:15px;padding:12px 28px;border-radius:8px;"">
                        {WebUtility.HtmlEncode(ctaLabel)}
                    </a>
                </div>
                <p style=""margin:12px 0 0;font-size:12px;color:#64748B;text-align:center;word-break:break-all;"">
                    Buton çalışmazsa bağlantıyı tarayıcınıza yapıştırın:<br />
                    <a href=""{WebUtility.HtmlEncode(ctaUrl)}"" style=""color:#2B5B84;"">{WebUtility.HtmlEncode(ctaUrl)}</a>
                </p>"
            : string.Empty;

        return $@"<!DOCTYPE html>
<html lang=""tr"">
<head>
    <meta charset=""utf-8"" />
    <meta name=""viewport"" content=""width=device-width, initial-scale=1.0"" />
    <title>{safeTitle}</title>
</head>
<body style=""margin:0;padding:0;background-color:#F8FAFC;font-family:'Segoe UI',Roboto,Helvetica,Arial,sans-serif;color:#0F172A;"">
    <div style=""display:none;max-height:0;overflow:hidden;opacity:0;"">{safePreheader}</div>
    <table role=""presentation"" width=""100%"" cellpadding=""0"" cellspacing=""0"" style=""background-color:#F8FAFC;padding:32px 16px;"">
        <tr>
            <td align=""center"">
                <table role=""presentation"" width=""100%"" cellpadding=""0"" cellspacing=""0"" style=""max-width:600px;background-color:#FFFFFF;border:1px solid #E2E8F0;border-radius:12px;overflow:hidden;"">
                    <!-- Üst Marka Şeridi -->
                    <tr>
                        <td style=""background:linear-gradient(135deg,#14284B 0%,#2B5B84 100%);padding:24px 32px;"">
                            <div style=""font-size:22px;font-weight:800;color:#FFFFFF;letter-spacing:-0.02em;"">
                                Alumni<span style=""color:#F59E0B;"">.</span>
                            </div>
                            <div style=""font-size:12px;color:rgba(255,255,255,0.82);margin-top:4px;"">
                                Üniversite Mezun ve Kariyer Ağı
                            </div>
                        </td>
                    </tr>
                    <!-- Gövde -->
                    <tr>
                        <td style=""padding:32px;"">
                            <h1 style=""margin:0 0 20px;font-size:22px;font-weight:700;color:#14284B;line-height:1.3;"">
                                {safeTitle}
                            </h1>
                            {bodyHtml}
                            {ctaBlock}
                        </td>
                    </tr>
                    <!-- Alt Bilgi -->
                    <tr>
                        <td style=""background-color:#F1F5F9;border-top:1px solid #E2E8F0;padding:18px 32px;text-align:center;font-size:12px;color:#64748B;"">
                            &copy; 2026 <strong>Alumni Platform</strong> — Üniversite Mezun ve Kariyer Ağı<br />
                            Bu e-posta otomatik olarak gönderilmiştir.
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
    </table>
</body>
</html>";
    }
}
