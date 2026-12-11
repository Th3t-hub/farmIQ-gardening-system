using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.Configuration;
using System.Web.UI.WebControls;
using System.IO;
using System.Collections.Generic;

namespace FarmIQ
{
    public partial class AddEditGallery : System.Web.UI.Page
    {
        private string connectionString = WebConfigurationManager.ConnectionStrings["FarmIQDB"].ConnectionString;
        private int photoId = 0;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["UserID"] == null || (int)Session["RoleID"] != 1)
            {
                Response.Redirect("index.aspx");
            }

            if (Request.QueryString["id"] != null)
            {
                photoId = Convert.ToInt32(Request.QueryString["id"]);
            }

            if (!IsPostBack)
            {
                if (photoId > 0)
                {
                    LoadPhotoData();
                    formTitle.InnerText = "ပြခန်းပုံပြင်ဆင်ရန်";
                }
                else
                {
                    formTitle.InnerText = "ပုံအသစ်တင်ရန်";
                }
            }
        }

        private void LoadPhotoData()
        {
            string query = "SELECT * FROM Gallery WHERE PhotoID = @PhotoID";
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@PhotoID", photoId);
                    con.Open();
                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.Read())
                    {
                        hdnPhotoId.Value = photoId.ToString();
                        txtTitle.Text = reader["Title"].ToString();
                        txtDescription.Text = reader["Description"].ToString();
                    }
                }
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            string title = txtTitle.Text;
            string description = txtDescription.Text;
            string imagePath = "";
            int adminId = (int)Session["UserID"];

            if (fuPhoto.HasFile)
            {
                string fileName = Path.GetFileName(fuPhoto.PostedFile.FileName);
                string uniqueFileName = Guid.NewGuid().ToString() + "_" + fileName;
                string serverPath = Server.MapPath("images/gallery/") + uniqueFileName;
                fuPhoto.SaveAs(serverPath);
                imagePath = uniqueFileName;
            }

            string query;
            if (photoId > 0)
            {
                query = @"UPDATE Gallery SET Title = @Title, Description = @Description, AdminID = @AdminID";
                if (!string.IsNullOrEmpty(imagePath))
                {
                    query += ", ImagePath = @ImagePath";
                }
                query += " WHERE PhotoID = @PhotoID";
            }
            else
            {
                query = @"INSERT INTO Gallery (Title, Description, ImagePath, AdminID, DateUploaded) 
                          VALUES (@Title, @Description, @ImagePath, @AdminID, GETDATE())";
            }

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@Title", title);
                    cmd.Parameters.AddWithValue("@Description", description);
                    cmd.Parameters.AddWithValue("@AdminID", adminId);

                    if (!string.IsNullOrEmpty(imagePath))
                    {
                        cmd.Parameters.AddWithValue("@ImagePath", imagePath);
                    }

                    if (photoId > 0)
                    {
                        cmd.Parameters.AddWithValue("@PhotoID", photoId);
                    }
                    else // New photo without image
                    {
                        // New photo must have an image, so check again
                        if (string.IsNullOrEmpty(imagePath))
                        {
                            // Error handling here
                            lblMessage.Text = "ပုံထည့်ရန်လိုအပ်ပါသည်။";
                            lblMessage.CssClass = "alert alert-danger mt-3";
                            lblMessage.Visible = true;
                            return;
                        }
                    }

                    con.Open();
                    cmd.ExecuteNonQuery();
                }
            }

            Response.Redirect("GalleryManagement.aspx");
        }
    }
}