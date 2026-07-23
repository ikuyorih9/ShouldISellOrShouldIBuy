using System.Text.Json;
using System.Net;
using System.Net.Mail; 

public class EmailService {
    private readonly SmtpClient smtpClient;
    private readonly MailAddress from;
    private readonly MailAddress to;

    public EmailService(EmailConfig emailConfig, string destination)
    {
        from = new MailAddress(emailConfig.user);
        to = new MailAddress(destination);
        
        smtpClient = new SmtpClient();
        smtpClient.Host = emailConfig.server;
        smtpClient.Port = emailConfig.port;
        smtpClient.Credentials = new NetworkCredential(emailConfig.user, emailConfig.password);
        smtpClient.EnableSsl = emailConfig.ssl;
    }

    public void send(string subject, string body){
        try{
            using MailMessage email = new MailMessage(from, to);
            email.Subject = subject;
            email.Body = body;
            smtpClient.Send(email);
        }
        catch(Exception e){
            Console.WriteLine($"Exception: não foi possível enviar o email: {e.Message}");
        }
    }
}