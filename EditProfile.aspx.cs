using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.Configuration;
using System.Web.UI.WebControls;
using System.Security.Cryptography;
using System.Text;
using System.IO;

namespace FarmIQ
{
    public partial class EditProfile : System.Web.UI.Page
    {
        private string connectionString = WebConfigurationManager.ConnectionStrings["FarmIQDB"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["UserID"] == null)
            {
                Response.Redirect("Login.aspx");
            }

            if (!IsPostBack)
            {
                LoadUserProfile();
            }
        }

        private void LoadUserProfile()
        {
            int userId = (int)Session["UserID"];
            string query = "SELECT FullName, Username, Email, PhoneNumber, Location, LastUsernameChangeDate, ProfilePicturePath FROM Users WHERE UserID = @UserID";

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@UserID", userId);
                    con.Open();
                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.Read())
                    {
                        hdnUserId.Value = userId.ToString();
                        txtFullName.Text = reader["FullName"].ToString();
                        txtUsername.Text = reader["Username"].ToString();
                        txtEmail.Text = reader["Email"].ToString();
                        txtPhoneNumber.Text = reader["PhoneNumber"].ToString();
                        txtLocation.Text = reader["Location"].ToString();

                        // LastUsernameChangeDate ကို HiddenField ထဲမှာသိမ်းပါ
                        if (reader["LastUsernameChangeDate"] != DBNull.Value)
                        {
                            hdnLastUsernameChangeDate.Value = reader["LastUsernameChangeDate"].ToString();
                        }

                        // Profile Picture ကိုပြသပါ
                        if (reader["ProfilePicturePath"] != DBNull.Value)
                        {
                            imgProfilePreview.ImageUrl = "~/images/profiles/" + reader["ProfilePicturePath"].ToString();
                        }

                        // Username ကိုပြောင်းခွင့်ရှိမရှိစစ်ပါ
                        if (string.IsNullOrEmpty(hdnLastUsernameChangeDate.Value))
                        {
                            txtUsername.Enabled = true;
                            usernameChangeHint.InnerText = "သင်၏ username ကိုပထမဆုံးအကြိမ် ပြောင်းလဲနိုင်ပါသည်။";
                        }
                        else if (Convert.ToDateTime(hdnLastUsernameChangeDate.Value).AddDays(30) < DateTime.Now)
                        {
                            txtUsername.Enabled = true;
                            usernameChangeHint.InnerText = "Username ကို ရက် ၃၀ ပြည့်သွားပြီဖြစ်၍ ပြောင်းလဲနိုင်ပါသည်။";
                        }
                    }
                }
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

        protected void btnSave_Click(object sender, EventArgs e)
        {
            int userId = Convert.ToInt32(Session["UserID"]);
            string fullName = txtFullName.Text;
            string email = txtEmail.Text;
            string phoneNumber = txtPhoneNumber.Text;
            string location = txtLocation.Text;
            string newUsername = txtUsername.Text;
            string newPassword = txtNewPassword.Text;

            string query = @"UPDATE Users SET FullName = @FullName, Email = @Email, PhoneNumber = @PhoneNumber, Location = @Location";
            string profilePicturePath = null;

            // Profile ပုံအသစ်တင်ထားရင် save ပါ
            if (fuProfilePicture.HasFile)
            {
                string fileName = Path.GetFileName(fuProfilePicture.PostedFile.FileName);
                profilePicturePath = userId.ToString() + "_" + fileName; // ပုံနာမည်ကို userId နဲ့တွဲပြီး သိမ်းပါ
                string serverPath = Server.MapPath("~/images/profiles/") + profilePicturePath;
                fuProfilePicture.SaveAs(serverPath);
                query += ", ProfilePicturePath = @ProfilePicturePath";
            }

            if (newUsername != Session["Username"].ToString())
            {
                query += ", Username = @Username, LastUsernameChangeDate = GETDATE()";
            }

            if (!string.IsNullOrEmpty(newPassword))
            {
                string hashedPassword = HashPassword(newPassword);
                query += ", PasswordHash = @PasswordHash";
            }
            query += " WHERE UserID = @UserID";

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@FullName", fullName);
                    cmd.Parameters.AddWithValue("@Email", email);
                    cmd.Parameters.AddWithValue("@PhoneNumber", phoneNumber);
                    cmd.Parameters.AddWithValue("@Location", location);
                    cmd.Parameters.AddWithValue("@UserID", userId);

                    if (!string.IsNullOrEmpty(profilePicturePath))
                    {
                        cmd.Parameters.AddWithValue("@ProfilePicturePath", profilePicturePath);
                    }
                    if (newUsername != Session["Username"].ToString())
                    {
                        cmd.Parameters.AddWithValue("@Username", newUsername);
                    }
                    if (!string.IsNullOrEmpty(newPassword))
                    {
                        cmd.Parameters.AddWithValue("@PasswordHash", HashPassword(newPassword));
                    }

                    con.Open();
                    cmd.ExecuteNonQuery();
                }
            }

            // Successfully updated
            Response.Redirect("UserProfile.aspx");
        }
    }
}