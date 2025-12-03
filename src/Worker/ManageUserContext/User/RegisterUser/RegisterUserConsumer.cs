using Microsoft.AspNetCore.Identity.UI.Services;
using Worker.Services;

namespace Worker.ManageUserContext.User.RegisterUser;

public class RegisterUserConsumer(
    IEmailSender emailSender,
    RegisterUserTelemetry telemetry)
{
    public async Task HandleAsync(RegisterUserMessage message)
    {
        telemetry.ReceivedMessage(message);

        var template = await new EmailTemplateRendererBuilder("WelcomeEmail")
            .With("Name", message.Name)
            .With("Year", DateTime.Now.Year.ToString())
            .Build();

        telemetry.SendingEmail(message);

        await emailSender.SendEmailAsync(message.Email, "Bem-vindo", template);

        telemetry.EmailSent(message);
    }
}