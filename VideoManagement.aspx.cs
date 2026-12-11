using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.Configuration;
using System.Web.UI.WebControls;
using System.Collections.Generic;

namespace FarmIQ
{
    public partial class VideoManagement : System.Web.UI.Page
    {
        private string connectionString = WebConfigurationManager.ConnectionStrings["FarmIQDB"].ConnectionString;

        private Dictionary<string, string> myanmarTranslations = new Dictionary<string, string>
        {
            {"Fruit/Vegetable", "သီးပင်စားပင်"},
            {"Flower", "ပန်းပင်"},
            {"Medicinal Plant", "ဆေးဖက်ဝင်အပင်"},
            {"General Knowledge", "အထွေထွေဗဟုသုတ"},
        };

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["UserID"] == null || (int)Session["RoleID"] != 1)
            {
                Response.Redirect("index.aspx");
            }

            if (!IsPostBack)
            {
                BindPlantTypesDropdown();
                BindGridView();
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

            DataTable translatedDt = new DataTable();
            translatedDt.Columns.Add("PlantTypeID", typeof(int));
            translatedDt.Columns.Add("TypeName", typeof(string));

            foreach (DataRow row in dt.Rows)
            {
                string englishName = row["TypeName"].ToString();
                string myanmarName = myanmarTranslations.ContainsKey(englishName) ? myanmarTranslations[englishName] : englishName;
                translatedDt.Rows.Add(Convert.ToInt32(row["PlantTypeID"]), myanmarName);
            }

            ddlPlantTypes.DataSource = translatedDt;
            ddlPlantTypes.DataTextField = "TypeName";
            ddlPlantTypes.DataValueField = "PlantTypeID";
            ddlPlantTypes.DataBind();
            ddlPlantTypes.Items.Insert(0, new ListItem("အားလုံး", "0"));
        }

        private void BindGridView()
        {
            string whereClause = "";
            if (ddlPlantTypes.SelectedValue != "0")
            {
                whereClause = $" WHERE v.PlantTypeID = {ddlPlantTypes.SelectedValue}";
            }

            string query = $@"SELECT v.VideoID, v.Title, v.ThumbnailURL, pt.TypeName
                             FROM Videos v
                             JOIN PlantTypes pt ON v.PlantTypeID = pt.PlantTypeID" + whereClause;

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

            if (dt.Rows.Count > 0)
            {
                dt.Columns.Add("TypeName_MM", typeof(string));
                foreach (DataRow row in dt.Rows)
                {
                    string englishName = row["TypeName"].ToString();
                    if (myanmarTranslations.ContainsKey(englishName))
                    {
                        row["TypeName_MM"] = myanmarTranslations[englishName];
                    }
                    else
                    {
                        row["TypeName_MM"] = englishName;
                    }
                }
                gvVideos.DataSource = dt;
                gvVideos.DataBind();
            }
        }

        protected void ddlPlantTypes_SelectedIndexChanged(object sender, EventArgs e)
        {
            BindGridView();
        }

        protected void gvVideos_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            int videoId = Convert.ToInt32(e.CommandArgument);
            if (e.CommandName == "DeleteVideo")
            {
                DeleteVideo(videoId);
                BindGridView();
            }
        }

        private void DeleteVideo(int videoId)
        {
            string query = "DELETE FROM Videos WHERE VideoID = @VideoID";
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@VideoID", videoId);
                    con.Open();
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}