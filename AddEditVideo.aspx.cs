using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.Configuration;
using System.Web.UI.WebControls;
using System.IO;
using System.Collections.Generic;
using System.Web;

namespace FarmIQ
{
    public partial class AddEditVideo : System.Web.UI.Page
    {
        private string connectionString = WebConfigurationManager.ConnectionStrings["FarmIQDB"].ConnectionString;
        private int videoId = 0;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["UserID"] == null || (int)Session["RoleID"] != 1)
            {
                Response.Redirect("index.aspx");
            }

            if (Request.QueryString["id"] != null)
            {
                videoId = Convert.ToInt32(Request.QueryString["id"]);
            }

            if (!IsPostBack)
            {
                BindPlantTypesDropdown();
                if (videoId > 0)
                {
                    LoadVideoData();
                    formTitle.InnerText = "ဗီဒီယိုပြင်ဆင်ရန်";
                }
                else
                {
                    formTitle.InnerText = "ဗီဒီယိုအသစ်ထည့်ရန်";
                }
            }
        }

        private void BindPlantTypesDropdown()
        {
            string query = "SELECT PlantTypeID, TypeName FROM PlantTypes";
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

            ddlPlantType.DataSource = dt;
            ddlPlantType.DataTextField = "TypeName";
            ddlPlantType.DataValueField = "PlantTypeID";
            ddlPlantType.DataBind();
        }

        private void LoadVideoData()
        {
            string query = "SELECT * FROM Videos WHERE VideoID = @VideoID";
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@VideoID", videoId);
                    con.Open();
                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.Read())
                    {
                        hdnVideoId.Value = videoId.ToString();
                        txtTitle.Text = reader["Title"].ToString();
                        txtDescription.Text = reader["Description"].ToString();
                        txtVideoURL.Text = reader["VideoURL"].ToString();
                        ddlPlantType.SelectedValue = reader["PlantTypeID"].ToString();
                    }
                }
            }
        }

        private string GetYouTubeThumbnailUrl(string videoUrl)
        {
            try
            {
                Uri uri = new Uri(videoUrl);
                string videoId = HttpUtility.ParseQueryString(uri.Query).Get("v");
                if (!string.IsNullOrEmpty(videoId))
                {
                    return $"https://img.youtube.com/vi/{videoId}/hqdefault.jpg";
                }
            }
            catch
            {
                // URL မှားနေရင် null ပြန်ပေးပါ
            }
            return null;
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            string title = txtTitle.Text;
            string description = txtDescription.Text;
            string videoUrl = txtVideoURL.Text;
            int plantTypeId = Convert.ToInt32(ddlPlantType.SelectedValue);

            string thumbnailUrl = GetYouTubeThumbnailUrl(videoUrl);

            string query;
            if (videoId > 0)
            {
                query = @"UPDATE Videos SET Title = @Title, Description = @Description, VideoURL = @VideoURL, ThumbnailURL = @ThumbnailURL, PlantTypeID = @PlantTypeID WHERE VideoID = @VideoID";
            }
            else
            {
                query = @"INSERT INTO Videos (Title, Description, VideoURL, ThumbnailURL, PlantTypeID) 
                          VALUES (@Title, @Description, @VideoURL, @ThumbnailURL, @PlantTypeID)";
            }

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@Title", title);
                    cmd.Parameters.AddWithValue("@Description", description);
                    cmd.Parameters.AddWithValue("@VideoURL", videoUrl);
                    cmd.Parameters.AddWithValue("@ThumbnailURL", (object)thumbnailUrl ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@PlantTypeID", plantTypeId);

                    if (videoId > 0)
                    {
                        cmd.Parameters.AddWithValue("@VideoID", videoId);
                    }

                    con.Open();
                    cmd.ExecuteNonQuery();
                }
            }

            Response.Redirect("VideoManagement.aspx");
        }
    }
}