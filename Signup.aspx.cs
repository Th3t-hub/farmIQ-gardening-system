using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.Configuration;
using System.Web.UI.WebControls;
using System.Security.Cryptography;
using System.Text;

namespace FarmIQ
{
    public partial class Signup : System.Web.UI.Page
    {
        private string connectionString = WebConfigurationManager.ConnectionStrings["FarmIQDB"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["UserID"] != null)
            {
                Response.Redirect("index.aspx");
            }
        }

        private string HashPassword(string password)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
                StringBuilder builder = new StringBuilder();
                foreach (byte b in bytes)
                {
                    builder.Append(b.ToString("x2"));
                }
                return builder.ToString();
            }
        }

        private string GetSetting(string key)
        {
            string value = "";
            string query = "SELECT SettingValue FROM Settings WHERE SettingKey = @Key";
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@Key", key);
                    con.Open();
                    object result = cmd.ExecuteScalar();
                    if (result != null)
                    {
                        value = result.ToString();
                    }
                }
            }
            return value;
        }

        protected void btnSignup_Click(object sender, EventArgs e)
        {
            string allowSignup = GetSetting("AllowPublicSignup");
            if (allowSignup == "False")
            {
                lblMessage.Text = "အကောင့်ဖွင့်ခွင့်ကို ယာယီပိတ်ထားပါသည်။";
                lblMessage.Visible = true;
                return;
            }

            int minPasswordLength = 6;
            string minLengthSetting = GetSetting("PasswordMinLength");
            if (!string.IsNullOrEmpty(minLengthSetting))
            {
                minPasswordLength = Convert.ToInt32(minLengthSetting);
            }

            if (txtPassword.Text.Length < minPasswordLength)
            {
                lblMessage.Text = $"Password သည် အနည်းဆုံး {minPasswordLength} လုံးရှိရပါမည်။";
                lblMessage.Visible = true;
                return;
            }

            try
            {
                string passwordHash = HashPassword(txtPassword.Text);

                string checkQuery = "SELECT COUNT(*) FROM Users WHERE Username = @Username OR Email = @Email";
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand(checkQuery, con))
                    {
                        cmd.Parameters.AddWithValue("@Username", txtUsername.Text);
                        cmd.Parameters.AddWithValue("@Email", txtEmail.Text);
                        con.Open();
                        int userCount = (int)cmd.ExecuteScalar();
                        if (userCount > 0)
                        {
                            lblMessage.Text = "ဤ Username သို့မဟုတ် Email ကို အသုံးပြုပြီးသားဖြစ်ပါသည်။";
                            lblMessage.Visible = true;
                            return;
                        }
                    }
                }

                string query = "INSERT INTO Users (FullName, Username, Email, PhoneNumber, PasswordHash, RoleID, CreatedAt, IsActive) VALUES (@FullName, @Username, @Email, @PhoneNumber, @PasswordHash, 2, GETDATE(), 1)";

                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@FullName", txtFullName.Text);
                        cmd.Parameters.AddWithValue("@Username", txtUsername.Text);
                        cmd.Parameters.AddWithValue("@Email", txtEmail.Text);
                        cmd.Parameters.AddWithValue("@PhoneNumber", txtPhoneNumber.Text);
                        cmd.Parameters.AddWithValue("@PasswordHash", passwordHash);

                        con.Open();
                        cmd.ExecuteNonQuery();
                    }
                }

                Response.Redirect("index.aspx");
            }
            catch (Exception ex)
            {
                lblMessage.Text = "Error: " + ex.Message;
                lblMessage.Visible = true;
            }
        }
    }
}