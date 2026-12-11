using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.Configuration;
using System.Web.UI.WebControls;
using System.Collections.Generic;

namespace FarmIQ
{
    public partial class Gallery : System.Web.UI.Page
    {
        private string connectionString = WebConfigurationManager.ConnectionStrings["FarmIQDB"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindPhotos();
            }
        }

        private void BindPhotos()
        {
            string query = @"SELECT g.PhotoID, g.Title, g.Description, g.ImagePath, u.Username 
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
                    rpGallery.DataSource = dt;
                    rpGallery.DataBind();
                }
            }

            if (dt.Rows.Count > 0)
            {
                rpGallery.DataSource = dt;
                rpGallery.DataBind();
                lblNoPhotos.Visible = false;
            }
            else
            {
                rpGallery.DataSource = null;
                rpGallery.DataBind();
                lblNoPhotos.Visible = true;
            }
        }
    }
}