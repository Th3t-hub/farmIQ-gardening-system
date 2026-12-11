using System;
using System.Net.Mail;
using System.Net;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace FarmIQ
{
    public partial class Contact : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // Nothing to do on Page_Load for this simple form
        }

        protected void btnSend_Click(object sender, EventArgs e)
        {
            // Form ကနေ inputs တွေကိုယူပါ
            string name = txtName.Text;
            string userEmail = txtEmail.Text;
            string subject = txtSubject.Text;
            string message = txtMessage.Text;

            try
            {
                // Gmail Server ကိုသုံးပြီး Email ပို့ရန်
                MailMessage mail = new MailMessage();
                mail.From = new MailAddress(userEmail, name);
                mail.To.Add("happypetals995@gmail.com"); // Admin ရဲ့ email
                mail.Subject = subject;
                mail.Body = $"Message from: {name} ({userEmail})\n\n{message}";
                mail.IsBodyHtml = false;

                SmtpClient smtp = new SmtpClient("smtp.gmail.com", 587);
                smtp.EnableSsl = true;
                smtp.DeliveryMethod = SmtpDeliveryMethod.Network;
                smtp.UseDefaultCredentials = false;
                smtp.Credentials = new NetworkCredential("happypetals995@gmail.com", "cxcp bzsx ictt uysp");

                smtp.Send(mail);

                lblMessage.Text = "သင့်ရဲ့မေးမြန်းချက်ကို လက်ခံရရှိပါပြီ။ မကြာခင်ပြန်လည်ဖြေကြားပေးပါမယ်။";
                lblMessage.CssClass = "alert alert-success mt-3";
                lblMessage.Visible = true;

                // Form ကိုရှင်းပါ
                txtName.Text = "";
                txtEmail.Text = "";
                txtSubject.Text = "";
                txtMessage.Text = "";
            }
            catch (Exception ex)
            {
                lblMessage.Text = "မေးခွန်းပို့ရန် အဆင်မပြေပါ။ နောက်တစ်ကြိမ်ကြိုးစားကြည့်ပါ။ Error: " + ex.Message;
                lblMessage.CssClass = "alert alert-danger mt-3";
                lblMessage.Visible = true;
            }
        }
    }
}