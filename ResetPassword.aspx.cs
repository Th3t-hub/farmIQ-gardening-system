using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.Configuration;
using System.Web.UI.WebControls;
using System.Security.Cryptography;
using System.Text;

namespace FarmIQ
{
    public partial class ResetPassword : System.Web.UI.Page
    {
        private string connectionString = WebConfigurationManager.ConnectionStrings["FarmIQDB"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (Request.QueryString["token"] != null)
                {
                    string token = Request.QueryString["token"];
                    if (ValidateToken(token))
                    {
                        pnlResetForm.Enabled = true;
                        hdnToken.Value = token;
                        lblMessage.Text = "သင့် password အသစ်ကို ဖြည့်သွင်းပါ။";
                        lblMessage.CssClass = "alert alert-success";
                        lblMessage.Visible = true;
                    }
                    else
                    {
                        lblMessage.Text = "Link မမှန်ကန်ပါ သို့မဟုတ် သက်တမ်းကုန်ဆုံးနေပါပြီ။";
                        lblMessage.CssClass = "alert alert-danger";
                        lblMessage.Visible = true;
                    }
                }
                else
                {
                    lblMessage.Text = "Password ပြန်လည်သတ်မှတ်ရန်အတွက် link ကိုဖြည့်ပါ။";
                    lblMessage.CssClass = "alert alert-danger";
                    lblMessage.Visible = true;
                }
            }
        }

        private bool ValidateToken(string token)
        {
            bool isValid = false;
            string query = "SELECT UserID FROM PasswordResetTokens WHERE Token = @Token AND ExpiresAt > GETDATE()";

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@Token", token);
                    con.Open();
                    object result = cmd.ExecuteScalar();
                    if (result != null)
                    {
                        hdnUserId.Value = result.ToString();
                        isValid = true;
                    }
                }
            }
            return isValid;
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

        protected void btnReset_Click(object sender, EventArgs e)
        {
            if (txtNewPassword.Text != txtConfirmPassword.Text)
            {
                lblMessage.Text = "Password များမတူညီပါ။";
                lblMessage.CssClass = "alert alert-danger";
                lblMessage.Visible = true;
                return;
            }

            int userId = Convert.ToInt32(hdnUserId.Value);
            string hashedPassword = HashPassword(txtNewPassword.Text);

            string updateQuery = "UPDATE Users SET PasswordHash = @PasswordHash WHERE UserID = @UserID";
            string deleteTokenQuery = "DELETE FROM PasswordResetTokens WHERE Token = @Token";

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();
                SqlTransaction transaction = con.BeginTransaction();

                try
                {
                    using (SqlCommand updateCmd = new SqlCommand(updateQuery, con, transaction))
                    {
                        updateCmd.Parameters.AddWithValue("@PasswordHash", hashedPassword);
                        updateCmd.Parameters.AddWithValue("@UserID", userId);
                        updateCmd.ExecuteNonQuery();
                    }

                    using (SqlCommand deleteCmd = new SqlCommand(deleteTokenQuery, con, transaction))
                    {
                        deleteCmd.Parameters.AddWithValue("@Token", hdnToken.Value);
                        deleteCmd.ExecuteNonQuery();
                    }

                    transaction.Commit();
                    lblMessage.Text = "Password ပြန်လည်သတ်မှတ်ခြင်းအောင်မြင်ပါသည်။";
                    lblMessage.CssClass = "alert alert-success";
                    lblMessage.Visible = true;
                    pnlResetForm.Enabled = false; // Form ကိုပိတ်ပါ

                    // 3 စက္ကန့်အကြာတွင် login page သို့ redirect လုပ်ပါ
                    ClientScript.RegisterStartupScript(this.GetType(), "redirect", "setTimeout(function(){ window.location.href = 'index.aspx'; }, 3000);", true);
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    lblMessage.Text = "Error: " + ex.Message;
                    lblMessage.CssClass = "alert alert-danger";
                    lblMessage.Visible = true;
                }
            }
        }
    }
}