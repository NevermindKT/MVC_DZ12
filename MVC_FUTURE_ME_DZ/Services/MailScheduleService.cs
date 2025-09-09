using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using MVC_FUTURE_ME_DZ.Data;
using MVC_FUTURE_ME_DZ.Models;
using System.Net;
using System.Net.Mail;

namespace MVC_FUTURE_ME_DZ.Services
{
    public class MailScheduleService : BackgroundService
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly ILogger<MailScheduleService> _logger;

        private readonly SmtpSettings _smtpSettings;

        public MailScheduleService(IServiceProvider services, ILogger<MailScheduleService> logger, IOptions<SmtpSettings> smtpOptions)
        {
            _serviceProvider = services;
            _logger = logger;
            _smtpSettings = smtpOptions.Value;
        }

        private async Task SendEmailAsync(Message email)
        {
            using (var client = new SmtpClient(_smtpSettings.Host, _smtpSettings.Port))
            {
                client.Credentials = new NetworkCredential(_smtpSettings.UserName, _smtpSettings.Password);
                client.EnableSsl = _smtpSettings.EnableSsl;

                var mailMessage = new MailMessage
                {
                    From = new MailAddress(_smtpSettings.UserName, _smtpSettings.FromName),
                    Subject = email.Subject,
                    Body = email.Body,
                    IsBodyHtml = true
                };

                mailMessage.To.Add(email.To);

                await client.SendMailAsync(mailMessage);
            }
        }

        protected override async Task ExecuteAsync(CancellationToken cancellationToken)
        {
            while (!cancellationToken.IsCancellationRequested)
            {
                using (var scope = _serviceProvider.CreateScope())
                {
                    var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
                    var pending = await context.Messages
                        .Where(e => !e.IsSent && e.ScheduledTime <= DateTime.UtcNow)
                        .ToListAsync(cancellationToken);

                    foreach (var email in pending)
                    {
                        try
                        {
                            await SendEmailAsync(email);

                            email.IsSent = true;
                            context.Update(email);
                        }
                        catch (Exception ex)
                        {
                            _logger.LogError(ex, "Massage sending error.");
                        }
                    }

                    await Task.Delay(TimeSpan.FromMinutes(1), cancellationToken);
                }
            }
        }
    }
}
