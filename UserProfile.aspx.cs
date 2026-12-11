using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.Configuration;
using System.Web.UI.WebControls;

namespace FarmIQ
{
    public partial class UserProfile : System.Web.UI.Page
    {
        private string connectionString = WebConfigurationManager.ConnectionStrings["FarmIQDB"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["UserID"] == null)
            {
                Response.Redirect("Login.aspx"); // User Login မဝင်ရသေးရင် login page ကိုပို့ပါ
            }

            if (!IsPostBack)
            {
                BindUserProfile();
            }
        }

        private void BindUserProfile()
        {
            int userId = (int)Session["UserID"];
            string query = "SELECT FullName, Username, Email, PhoneNumber, Location, CreatedAt, ProfilePicturePath FROM Users WHERE UserID = @UserID";

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@UserID", userId);
                    con.Open();
                    SqlDataReader reader = cmd.ExecuteReader();

                    if (reader.Read())
                    {
                        lblFullName.Text = reader["FullName"].ToString();
                        lblUsername.Text = reader["Username"].ToString();
                        lblEmail.Text = reader["Email"].ToString();
                        lblPhoneNumber.Text = reader["PhoneNumber"].ToString();
                        lblLocation.Text = reader["Location"].ToString();
                        lblCreatedAt.Text = Convert.ToDateTime(reader["CreatedAt"]).ToShortDateString();

                        if (reader["ProfilePicturePath"] != DBNull.Value)
                        {
                            imgProfile.ImageUrl = "~/images/profiles/" + reader["ProfilePicturePath"].ToString();
                        }
                        else
                        {
                            // default profile picture
                            imgProfile.ImageUrl = "~/images/profiles/default.png";
                        }
                    }
                }
            }
        }
    }
}