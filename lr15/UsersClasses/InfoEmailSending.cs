namespace lr15.UsersClasses 
{
    public class StringPair
    {
        public string EmailAddress { get; set; }
        public string Name { get; set; }

        public StringPair(string email, string name)
        {
            EmailAddress = email;
            Name = name;
        }
    }

    public class InfoEmailSending
    {
        public string SmtpClientAddress { get; set; }
        public StringPair EmailAddressFrom { get; set; }
        public string EmailPassword { get; set; }
        public StringPair EmailAddressTo { get; set; }
        public string Subject { get; set; }
        public string Body { get; set; }

        public InfoEmailSending(string smtp, StringPair from, string pass, StringPair to, string subject, string body)
        {
            SmtpClientAddress = smtp;
            EmailAddressFrom = from;
            EmailPassword = pass;
            EmailAddressTo = to;
            Subject = subject;
            Body = body;
        }
    }
}
