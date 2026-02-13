using lr15.UsersClasses;
using System.Net;
using System.Net.Mail;

namespace lr15.UsersClasses
{
    public class SendingEmail
    {
        private InfoEmailSending info;

        public SendingEmail(InfoEmailSending infoEmail)
        {
            info = infoEmail;
        }

        public void Send()
        {
            MailAddress from = new MailAddress(info.EmailAddressFrom.EmailAddress, info.EmailAddressFrom.Name);
            MailAddress to = new MailAddress(info.EmailAddressTo.EmailAddress, info.EmailAddressTo.Name);

            MailMessage m = new MailMessage(from, to);
            m.Subject = info.Subject;
            m.Body = info.Body;

            SmtpClient smtp = new SmtpClient(info.SmtpClientAddress, 587);
            smtp.Credentials = new NetworkCredential(info.EmailAddressFrom.EmailAddress, info.EmailPassword);
            smtp.EnableSsl = true; 

            try
            {
                smtp.Send(m);
            }
            finally
            {
                m?.Dispose();
                smtp?.Dispose();
            }
        }
    }
}
