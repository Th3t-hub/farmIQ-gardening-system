using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.Configuration;
using System.Web.UI.WebControls;
using System.Security.Cryptography;
using System.Text;

namespace FarmIQ
{
    public partial class AddEditUser : System.Web.UI.Page
    {
        private string connectionString = WebConfigurationManager.ConnectionStrings["FarmIQDB"].ConnectionString;
        private int userId = 0;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["UserID"] == null || (int)Session["RoleID"] != 1)
            {
                Response.Redirect("index.aspx");
            }

            if (Request.QueryString["id"] != null)
            {
                userId = Convert.ToInt32(Request.QueryString["id"]);
            }

            if (!IsPostBack)
            {
                BindRolesDropdown();
                if (userId > 0)
                {
                    LoadUserData(userId);
                    formTitle.InnerText = "User ပြင်ဆင်ရန်";
                }
                else
                {
                    formTitle.InnerText = "အသုံးပြုသူအသစ်ထည့်ရန်";
                }
            }
        }

        private void BindRolesDropdown()
        {
            string query = "SELECT RoleID, RoleName FROM Roles";
            DataTable dt = new DataTable();

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    con.Open();
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    da.Fill(dt);
                }
            }

            ddlRole.DataSource = dt;
            ddlRole.DataTextField = "RoleName";
            ddlRole.DataValueField = "RoleID";
            ddlRole.DataBind();
        }

        private void LoadUserData(int userId)
        {
            string query = "SELECT * FROM Users WHERE UserID = @UserID";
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
                        txtEmail.Text = reader["Email"].ToString();
                        txtPhoneNumber.Text = reader["PhoneNumber"].ToString();
                        txtUsername.Text = reader["Username"].ToString();
                        ddlRole.SelectedValue = reader["RoleID"].ToString();
                        txtLocation.Text = reader["Location"].ToString();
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
            int userId = string.IsNullOrEmpty(hdnUserId.Value) ? 0 : Convert.ToInt32(hdnUserId.Value);
            string fullName = txtFullName.Text;
            string email = txtEmail.Text;
            string phoneNumber = txtPhoneNumber.Text;
            string location = txtLocation.Text;
            string username = txtUsername.Text;
            string password = txtPassword.Text;

            // Validation
            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(email) || (userId == 0 && string.IsNullOrEmpty(password)))
            {
                lblMessage.Text = "အချက်အလက်များကိုအပြည့်အစုံဖြည့်ပါ။";
                lblMessage.CssClass = "alert alert-danger";
                lblMessage.Visible = true;
                return;
            }

            string query;
            if (userId == 0) // New user
            {
                string passwordHash = HashPassword(password);
                query = @"INSERT INTO Users (FullName, Email, PhoneNumber, Username, PasswordHash, RoleID, Location, CreatedAt, IsActive) 
                          VALUES (@FullName, @Email, @PhoneNumber, @Username, @PasswordHash, @RoleID, @Location, GETDATE(), 1)";
            }
            else // Existing user
            {
                query = @"UPDATE Users SET FullName = @FullName, Email = @Email, PhoneNumber = @PhoneNumber, Username = @Username, RoleID = @RoleID, Location = @Location";
                if (!string.IsNullOrEmpty(password))
                {
                    query += ", PasswordHash = @PasswordHash";
                }
                query += " WHERE UserID = @UserID";
            }

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@FullName", fullName);
                    cmd.Parameters.AddWithValue("@Email", email);
                    cmd.Parameters.AddWithValue("@PhoneNumber", phoneNumber);
                    cmd.Parameters.AddWithValue("@Username", username);
                    cmd.Parameters.AddWithValue("@RoleID", ddlRole.SelectedValue);
                    cmd.Parameters.AddWithValue("@Location", location);

                    if (userId > 0)
                    {
                        cmd.Parameters.AddWithValue("@UserID", userId);
                        if (!string.IsNullOrEmpty(password))
                        {
                            cmd.Parameters.AddWithValue("@PasswordHash", HashPassword(password));
                        }
                    }
                    else
                    {
                        cmd.Parameters.AddWithValue("@PasswordHash", HashPassword(password));
                    }

                    con.Open();
                    cmd.ExecuteNonQuery();
                }
            }

            Response.Redirect("UserManagement.aspx");
        }
    }
}