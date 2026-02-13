using lr15.UsersClasses; 
using System;
using System.Windows.Forms;

namespace lr15
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void buttonSend_Click(object sender, EventArgs e)
        {
            try
            {
                StringPair senderMail = new StringPair("maks.interesov.06@bk.ru", "максон)");
                string appPassword = "TDMKClDCfYoollgF5ooz";

                StringPair receiverMail = new StringPair(textBoxEmail.Text, textBoxName.Text);

                string fullBody = textBoxBody.Text +
                                  $"\n\n--- Техническая информация ---\n" +
                                  $"Отправлено с ПК: {Environment.MachineName}\n" +
                                  $"Дата и время: {DateTime.Now}";
                InfoEmailSending info = new InfoEmailSending(
                    "smtp.mail.ru",
                    senderMail,
                    appPassword,
                    receiverMail,
                    textBoxSubject.Text,
                    fullBody
                );

                SendingEmail mailer = new SendingEmail(info);
                mailer.Send();

                MessageBox.Show("Письмо успешно улетело!", "Готово", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message, "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}
