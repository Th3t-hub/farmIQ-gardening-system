using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.Configuration;
using System.Web.UI.WebControls;
using System.Collections.Generic;

namespace FarmIQ
{
    public partial class GalleryManagement : System.Web.UI.Page
    {
        private string connectionString = WebConfigurationManager.ConnectionStrings["FarmIQDB"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["UserID"] == null || (int)Session["RoleID"] != 1)
            {
                Response.Redirect("index.aspx");
            }

            if (!IsPostBack)
            {
                BindGridView();
            }
        }

        private void BindGridView()
        {
            string query = @"SELECT g.PhotoID, g.Title, g.ImagePath, u.Username 
                             FROM Gallery g
                             JOIN Users u ON g.AdminID = u.UserID";

            DataTable dt = new DataTable();

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    con.Open();
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    da.Fill(dt);
                    gvGallery.DataSource = dt;
                    gvGallery.DataBind();
                }
            }
        }

        protected void gvGallery_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            int photoId = Convert.ToInt32(e.CommandArgument);
            if (e.CommandName == "DeletePhoto")
            {
                DeletePhoto(photoId);
                BindGridView();
            }
        }

        private void DeletePhoto(int photoId)
        {
            string query = "DELETE FROM Gallery WHERE PhotoID = @PhotoID";
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@PhotoID", photoId);
                    con.Open();
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}