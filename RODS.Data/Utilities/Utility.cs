using TSB.RODS.Data.OpenAPIs.CASS;
using System.Globalization;
using System.Net.Mail;
using System.Resources;
using TSB.RODS.Data.Core;
using TSB.RODS.Data;

namespace TSB.RODS.Data.Utilities
{
    public class Utility
    {
        public string? GetAppString(string stringId, string lang = "en-CA")
        {
            CultureInfo culture = CultureInfo.CreateSpecificCulture(lang);
            ResourceManager rm = new ResourceManager("ApplicationStrings", typeof(Utility).Assembly);

            return rm.GetString(stringId, culture);
        }

        /// <summary>
        /// Convert the string value to an integer value.
        /// If the string field does not contain a valid integer value, a value of zero will be returned.
        /// </summary>
        /// <param name="txt"></param>
        /// <returns>The integer value represented by the input string argument.</returns>
        public static int GetIntegerValue(string sNumber)
        {
            bool isNum = int.TryParse(sNumber, out int iNumber);

            if (isNum)
                return iNumber;
            else
                return 0;
        }

        /// <summary>
        /// Attempts to convert the string input to a decimal value.
        /// If the text field does not contain a valid decimal value, a value of zero will be returned.
        /// </summary>
        /// <param name="txt"></param>
        /// <returns></returns>
        public static decimal GetDecimalValue(string txt)
        {
            try
            {
                decimal.TryParse(txt, out decimal outValue);
                return outValue;
            }
            catch (Exception ex)
            {
                /// Rewrite with new _logger?

                //ElmahHelper.LogApplicationError(String.Format("Utilities.GetDecimalValue({0}:{1})", txt.ID, txt.Text), ex.Message, ex.StackTrace);
                return 0;
                throw;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="occurrence"></param>
        /// <param name="user"></param>
        /// <remarks>Replace the Config reader to retrieve appsettings.json values.</remarks>
        public static async System.Threading.Tasks.Task SendEmailAsync(OCCURRENCE occurrence, TSBUser user)
        {
            string smtpServer = System.Configuration.ConfigurationManager.AppSettings["SMTPServer"];
            string emailFrom = System.Configuration.ConfigurationManager.AppSettings["EmailFrom"];
            string emailTo = "";

            OccurrenceTeamMember investigator = (await TSBUser.GetAllTeamMembersForOccAsync(occurrence.OCC_ID)).Where(tm => tm.TeamRole.DisplayEng == "IIC").FirstOrDefault();

            //ToDo: Log a msg to track that investigator was not found
            if (investigator != null)
            {
                emailTo = investigator.Individual.Email;

                SmtpClient client = new SmtpClient(smtpServer);

                MailAddress from = new MailAddress(emailFrom, "RODS", System.Text.Encoding.UTF8);
                // Set destinations for the e-mail message.
                MailAddress to = new MailAddress(emailTo);
                // Specify the message content.
                MailMessage message = new MailMessage(from, to)
                {
                    Body = BuildIICMessage(occurrence, user, investigator.Individual.LastName),
                    // Include some non-ASCII characters in body and subject.
                    //string someArrows = new string(new char[] { '\u2190', '\u2191', '\u2192', '\u2193' });
                    //message.Body += Environment.NewLine + someArrows;
                    BodyEncoding = System.Text.Encoding.UTF8,
                    Subject = "A new investigation has been assigned to you",
                    SubjectEncoding = System.Text.Encoding.UTF8
                };
                // Set the method that is called back when the send operation ends.
                client.SendCompleted += new SendCompletedEventHandler(SendCompletedCallback);
                // The userState can be any object that allows your callback 
                // method to identify this send operation.
                // For this example, the userToken is a string constant.
                string userState = "IIC E-mail";
                client.SendAsync(message, userState);
            }

            //message.Dispose();
        }

        private static string BuildIICMessage(OCCURRENCE occurrence, TSBUser user, string investigatorName)
        {
            string msg = "";

            msg += "An investigation has been assigned to you:" + Environment.NewLine;
            msg += "Your Investigation Number is: " + occurrence.OCC_NO + Environment.NewLine;
            msg += "Mode: Rail" + Environment.NewLine;
            msg += "Occurrence Date: " + occurrence.OCC_DT.ToString() + Environment.NewLine;
            msg += "Common Name: " + investigatorName + Environment.NewLine;
            msg += "Class: " + occurrence.CLASS.DESC_ENG + Environment.NewLine;
            msg += "Region of Occurrence: " + occurrence.REGION_OCC.DESC_ENG + Environment.NewLine;
            //msg += "TSB Office Responsible: " + Environment.NewLine;
            msg += "Workspace: " + occurrence.WS_URL + Environment.NewLine;
            msg += Environment.NewLine;
            msg += "Occurrence generated by: " + user.UserID + Environment.NewLine;
            msg += Environment.NewLine;
            msg += "---------------------------------------------------------------------" + Environment.NewLine;
            msg += Environment.NewLine;
            msg += "Une enquête vous a été assignée:" + Environment.NewLine;
            msg += "Votre numéro d'enquête est: " + occurrence.OCC_NO + Environment.NewLine;
            msg += "Mode: Rail" + Environment.NewLine;
            msg += "Date de l'événement: " + occurrence.OCC_DT.ToString() + Environment.NewLine;
            msg += "Nom courant: " + investigatorName + Environment.NewLine;
            msg += "Classe: " + occurrence.CLASS.DESC_FRE + Environment.NewLine;
            msg += "Région de l'événement: " + occurrence.REGION_OCC.DESC_FRE + Environment.NewLine;
            //msg += "Bureau responsable du BST: " + Environment.NewLine;
            msg += "Espace de travail: " + occurrence.WS_URL + Environment.NewLine;
            msg += Environment.NewLine;
            msg += "Accident produit par: " + user.UserID + Environment.NewLine;


            return msg;
        }

        private static void SendCompletedCallback(object sender, System.ComponentModel.AsyncCompletedEventArgs e)
        {
            if (e.Error != null)
            {
                //ElmahHelper.LogApplicationError("Utilities:SendCompletedCallback", e.Error);
            }

        }

    }

}
