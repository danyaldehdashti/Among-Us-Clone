using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;

namespace The_Clue_Master_Server
{
    class SMTP
    {
        private static SmtpClient InitializeSmtpClient()
        {
            SmtpClient client = new SmtpClient("smtp.gmail.com", 587)
            {
                EnableSsl = true,
                Timeout = 10000,
                DeliveryMethod = SmtpDeliveryMethod.Network,
                UseDefaultCredentials = false,
                Credentials = new NetworkCredential("secretofthemansion@gmail.com", "jjkrkjruxfmovbhu") //qbnhtkpzmhrpdthe ~d8).#2LV
            };
            return client;
        }
        public static string GetRandomPasswordRecoveryID()
        {
            string _id = string.Empty;
            for (int i = 0; i < 5; i++)
            {
                Random r = new Random();
                int random = r.Next(0, 10);
                _id += random.ToString();

            }
            return _id;
        }
        public static async Task SendAutoMatchNotification(string _username)
        {
            List<string> _emailList = new List<string> { "tgkthefirst@gmail.com",
                                                      //  "nilofar.moh67@gmail.com",
                                                       //  "alishahi.amir1939@gmail.com",
                                                          "Khalilisepide131@gmail.com",
                                                           // "alidehdashti8383@gmail.com"
            };

            for (int i = 0; i < _emailList.Count; i++)
            {
                string _email = _emailList[i];
                SmtpClient client = InitializeSmtpClient();
                MailMessage msg = new MailMessage();
                msg.To.Add(_email);
                msg.From = new MailAddress("TheClue@Reaper.com");
                msg.Subject = "The Clue Auto Match Notice";

                string messageBody = ConstructAutoMatchNotice(_username);
                msg.Body = messageBody;

                try
                {
                    await client.SendMailAsync(msg);
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                    continue;
                }
            }
            
        }
        public static async Task<bool> SendPasswordRecoveryAsync(int _fromClient, string passwordRecoveryID, string _email)
        {
            SmtpClient client = InitializeSmtpClient();
            MailMessage msg = new MailMessage();
            msg.To.Add(_email);
            msg.From = new MailAddress("SecretOfMansion@Jinx.com");
            msg.Subject = "Secret Of The Mansion Password Recovery";
            string messageBody = ConstructRecoveryEmailPassword(passwordRecoveryID);
            msg.Body = messageBody;

            try
            {
                await client.SendMailAsync(msg);
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return false;
            }

        }

        private static string ConstructRecoveryEmailPassword(string passwordRecoveryID)
        {
            string messageBody = string.Empty;
            messageBody += "You have requested a password recovery process, here's the code for it.";
            messageBody += "\n";
            messageBody += "This code is valid for 5 minutes.";

            messageBody += "\n" + "\n";
            messageBody += "Code: \n";
            messageBody += passwordRecoveryID + "\n";
            messageBody += "If you didn't request for password recovery, ignore this email";
            return messageBody;
        }
        private static string ConstructAutoMatchNotice(string _username)
        {
            string messageBody = string.Empty;
            messageBody += " یک نفر میخواهد در سرور بازی کند جوین شین";
            messageBody += "\n";
            messageBody += _username;
            return messageBody;
        }
    }
}
