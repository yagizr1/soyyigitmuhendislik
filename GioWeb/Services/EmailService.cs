using System.Net;
using System.Net.Mail;
using System.Text;
using GioWeb.Models;
using Microsoft.Extensions.Options;

namespace GioWeb.Services;

public class SmtpOptions
{
    public const string SectionName = "Smtp";

    public bool Enabled { get; set; } = true;
    public string Host { get; set; } = "";
    public int Port { get; set; } = 587;
    public bool EnableSsl { get; set; } = true;
    public string User { get; set; } = "";
    public string Password { get; set; } = "";
    public string From { get; set; } = "";
    public string FromName { get; set; } = "Soyyiğit Mühendislik";
    /// <summary>İletişim formu bildirimlerinin gideceği adres.</summary>
    public string NotifyTo { get; set; } = "info@soyyigitmuhendislik.com";
}

public class EmailService
{
    private readonly SmtpOptions _opt;
    private readonly ILogger<EmailService> _log;

    public EmailService(IOptions<SmtpOptions> options, ILogger<EmailService> log)
    {
        _opt = options.Value;
        _log = log;
    }

    public bool IsConfigured =>
        _opt.Enabled
        && !string.IsNullOrWhiteSpace(_opt.Host)
        && !string.IsNullOrWhiteSpace(_opt.User)
        && !string.IsNullOrWhiteSpace(_opt.Password)
        && !string.IsNullOrWhiteSpace(EffectiveFrom);

    private string EffectiveFrom =>
        string.IsNullOrWhiteSpace(_opt.From) ? _opt.User : _opt.From;

    private string EffectiveNotifyTo =>
        string.IsNullOrWhiteSpace(_opt.NotifyTo) ? "info@soyyigitmuhendislik.com" : _opt.NotifyTo.Trim();

    public async Task<bool> SendContactNotificationAsync(ContactMessage msg, CancellationToken ct = default)
    {
        if (!IsConfigured)
        {
            _log.LogWarning("SMTP yapılandırılmamış — iletişim formu e-postası gönderilemedi.");
            return false;
        }

        var subjectRaw = string.IsNullOrWhiteSpace(msg.Subject) ? "Yeni iletişim formu mesajı" : msg.Subject.Trim();
        var subject = $"[İletişim] {subjectRaw}";
        var body = BuildContactHtml(msg);

        return await SendAsync(
            to: EffectiveNotifyTo,
            subject: subject,
            htmlBody: body,
            replyTo: msg.Email,
            ct: ct);
    }

    public async Task<bool> SendAsync(string to, string subject, string htmlBody, string? replyTo = null, CancellationToken ct = default)
    {
        if (!IsConfigured) return false;

        try
        {
            using var message = new MailMessage
            {
                From = new MailAddress(EffectiveFrom, _opt.FromName, Encoding.UTF8),
                Subject = subject,
                Body = htmlBody,
                IsBodyHtml = true,
                BodyEncoding = Encoding.UTF8,
                SubjectEncoding = Encoding.UTF8
            };
            message.To.Add(to.Trim());
            if (!string.IsNullOrWhiteSpace(replyTo) && replyTo.Contains('@'))
                message.ReplyToList.Add(new MailAddress(replyTo.Trim()));

            using var client = new SmtpClient(_opt.Host, _opt.Port)
            {
                EnableSsl = _opt.EnableSsl,
                DeliveryMethod = SmtpDeliveryMethod.Network,
                UseDefaultCredentials = false,
                Credentials = new NetworkCredential(_opt.User, _opt.Password)
            };

            await client.SendMailAsync(message, ct);
            _log.LogInformation("E-posta gönderildi: {To} / {Subject}", to, subject);
            return true;
        }
        catch (Exception ex)
        {
            _log.LogError(ex, "E-posta gönderilemedi: {To} / {Subject}", to, subject);
            return false;
        }
    }

    private static string BuildContactHtml(ContactMessage msg)
    {
        static string H(string? s) => WebUtility.HtmlEncode(s ?? "").Replace("\n", "<br/>");

        var when = (msg.CreatedAt == default ? DateTime.UtcNow : msg.CreatedAt)
            .ToLocalTime()
            .ToString("dd.MM.yyyy HH:mm");

        return $@"
<!DOCTYPE html>
<html lang=""tr"">
<body style=""margin:0;padding:0;background:#f1f5f9;font-family:Segoe UI,Arial,sans-serif;color:#0f172a;"">
  <table role=""presentation"" width=""100%"" cellpadding=""0"" cellspacing=""0"" style=""padding:24px 12px;"">
    <tr><td align=""center"">
      <table role=""presentation"" width=""600"" cellpadding=""0"" cellspacing=""0"" style=""max-width:600px;background:#ffffff;border-radius:12px;overflow:hidden;border:1px solid #e2e8f0;"">
        <tr>
          <td style=""background:#0f172a;color:#fff;padding:20px 24px;"">
            <div style=""font-size:13px;letter-spacing:.08em;text-transform:uppercase;opacity:.75;"">Soyyiğit Mühendislik</div>
            <div style=""font-size:20px;font-weight:700;margin-top:4px;"">Yeni İletişim Formu Mesajı</div>
          </td>
        </tr>
        <tr>
          <td style=""padding:24px;"">
            <table role=""presentation"" width=""100%"" cellpadding=""0"" cellspacing=""0"" style=""font-size:15px;line-height:1.5;"">
              <tr>
                <td style=""padding:10px 0;border-bottom:1px solid #f1f5f9;width:140px;color:#64748b;font-weight:600;"">Ad Soyad</td>
                <td style=""padding:10px 0;border-bottom:1px solid #f1f5f9;font-weight:700;"">{H(msg.Name)}</td>
              </tr>
              <tr>
                <td style=""padding:10px 0;border-bottom:1px solid #f1f5f9;color:#64748b;font-weight:600;"">E-posta</td>
                <td style=""padding:10px 0;border-bottom:1px solid #f1f5f9;""><a href=""mailto:{H(msg.Email)}"" style=""color:#c41e1e;text-decoration:none;"">{H(msg.Email)}</a></td>
              </tr>
              <tr>
                <td style=""padding:10px 0;border-bottom:1px solid #f1f5f9;color:#64748b;font-weight:600;"">Telefon</td>
                <td style=""padding:10px 0;border-bottom:1px solid #f1f5f9;"">{H(string.IsNullOrWhiteSpace(msg.Phone) ? "—" : msg.Phone)}</td>
              </tr>
              <tr>
                <td style=""padding:10px 0;border-bottom:1px solid #f1f5f9;color:#64748b;font-weight:600;"">Konu</td>
                <td style=""padding:10px 0;border-bottom:1px solid #f1f5f9;"">{H(string.IsNullOrWhiteSpace(msg.Subject) ? "—" : msg.Subject)}</td>
              </tr>
              <tr>
                <td style=""padding:10px 0;border-bottom:1px solid #f1f5f9;color:#64748b;font-weight:600;"">Tarih</td>
                <td style=""padding:10px 0;border-bottom:1px solid #f1f5f9;"">{H(when)}</td>
              </tr>
            </table>
            <div style=""margin-top:22px;"">
              <div style=""font-size:13px;font-weight:700;color:#64748b;text-transform:uppercase;letter-spacing:.06em;margin-bottom:8px;"">Mesaj</div>
              <div style=""background:#f8fafc;border:1px solid #e2e8f0;border-radius:10px;padding:16px;white-space:pre-wrap;"">{H(msg.Message)}</div>
            </div>
          </td>
        </tr>
        <tr>
          <td style=""padding:14px 24px;background:#f8fafc;color:#94a3b8;font-size:12px;"">
            Bu e-posta web sitesi iletişim formundan otomatik gönderilmiştir.
          </td>
        </tr>
      </table>
    </td></tr>
  </table>
</body>
</html>";
    }
}
