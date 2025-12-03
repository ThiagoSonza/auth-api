using Microsoft.AspNetCore.Identity.UI.Services;
using Worker.Services;

namespace Worker.ManageUserContext.Password.ResetPassword;

public class ResetPasswordConsumer(
    IEmailSender emailSender,
    ResetPasswordTelemetry telemetry)
{
    public async Task HandleAsync(ResetPasswordMessage message)
    {
        telemetry.ReceivedMessage(message);

        var template = await new EmailTemplateRendererBuilder("ResetPassword")
            .With("Name", message.Name)
            .With("Year", DateTime.Now.Year.ToString())
            .Build();

        telemetry.SendingEmail(message);

        await emailSender.SendEmailAsync(message.Email, "Sua senha foi alterada", template);

        telemetry.EmailSent(message);
    }
}
