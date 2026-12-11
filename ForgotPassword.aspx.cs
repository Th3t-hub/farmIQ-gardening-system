using System;
using System.Data;
using System.Data.SqlClient;
using System.Net;
using System.Net.Mail;
using System.Web.Configuration;
using System.Web.UI.WebControls;

namespace FarmIQ
{
    public partial class ForgotPassword : System.Web.UI.Page
    {
        private string connectionString = WebConfigurationManager.ConnectionStrings["FarmIQDB"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
        }

        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            string email = txtEmail.Text.Trim();
            if (string.IsNullOrEmpty(email))
            {
                lblMessage.Text = "Email ကိုဖြည့်ပေးပါ။";
                lblMessage.CssClass = "alert alert-danger";
                lblMessage.Visible = true;
                return;
            }

            int userId = GetUserIdByEmail(email);

            if (userId > 0)
            {
                // OTP generate လုပ်ပြီး database မှာသိမ်းပါ
                string token = GenerateRandomToken();
                SavePasswordResetToken(userId, token);

                // Email ပို့ပါ
                string resetLink = Request.Url.GetLeftPart(UriPartial.Authority) + ResolveUrl("~/ResetPassword.aspx?token=" + token);
                SendResetEmail(email, resetLink);

                lblMessage.Text = "သင့် email သို့ Password Reset Link ပို့ပေးလိုက်ပါပြီ။ စစ်ဆေးကြည့်ပါ။";
                lblMessage.CssClass = "alert alert-success";
                lblMessage.Visible = true;
                txtEmail.Text = "";
            }
            else
            {
                lblMessage.Text = "ဤ email ဖြင့်အသုံးပြုသူမရှိပါ။";
                lblMessage.CssClass = "alert alert-danger";
                lblMessage.Visible = true;
            }
        }

        private int GetUserIdByEmail(string email)
        {
            int userId = 0;
            string query = "SELECT UserID FROM Users WHERE Email = @Email";
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@Email", email);
                    con.Open();
                    object result = cmd.ExecuteScalar();
                    if (result != null)
                    {
                        userId = Convert.ToInt32(result);
                    }
                }
            }
            return userId;
        }

        private string GenerateRandomToken()
        {
            Random random = new Random();
            return random.Next(100000, 999999).ToString(); // 6-digit OTP
        }

        private void SavePasswordResetToken(int userId, string token)
        {
            string query = "INSERT INTO PasswordResetTokens (UserID, Token, ExpiresAt) VALUES (@UserID, @Token, @ExpiresAt)";
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@UserID", userId);
                    cmd.Parameters.AddWithValue("@Token", token);
                    cmd.Parameters.AddWithValue("@ExpiresAt", DateTime.Now.AddMinutes(15)); // 15 မိနစ်အတွင်းသက်တမ်းကုန်
                    con.Open();
                    cmd.ExecuteNonQuery();
                }
            }
        }

        private void SendResetEmail(string toEmail, string resetLink)
        {
            string senderEmail = "happypetals995@gmail.com";
            string appPassword = "cxcp bzsx ictt uysp";

            MailMessage mail = new MailMessage();
            mail.From = new MailAddress(senderEmail, "FarmIQ Support");
            mail.To.Add(toEmail);
            mail.Subject = "Password Reset Request for FarmIQ";
            mail.Body = "Password reset အတွက် OTP ကိုအသုံးပြုပြီး reset လုပ်ပါ။ \n\n" +
                        "OTP code: " + resetLink + "\n\n" +
                        "ဒီ link က 15 မိနစ်အတွင်း သက်တမ်းကုန်ပါမယ်။";
            mail.IsBodyHtml = false;

            SmtpClient smtp = new SmtpClient("smtp.gmail.com", 587);
            smtp.EnableSsl = true;
            smtp.DeliveryMethod = SmtpDeliveryMethod.Network;
            smtp.UseDefaultCredentials = false;
            smtp.Credentials = new NetworkCredential(senderEmail, appPassword);
            smtp.Send(mail);
        }
    }
}