using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.Configuration;
using System.Web.UI.WebControls;
using System.Collections.Generic;

namespace FarmIQ
{
    public partial class VideoLibrary : System.Web.UI.Page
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
            // user login ဝင်ထားခြင်းရှိမရှိ HiddenField ထဲကိုထည့်ပါ
            hdnIsLoggedIn.Value = (Session["UserID"] != null).ToString();

            if (!IsPostBack)
            {
                BindPlantTypesDropdown();
                BindVideos(null);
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

        private void BindVideos(int? plantTypeId)
        {
            string whereClause = plantTypeId.HasValue && plantTypeId.Value > 0 ? " WHERE v.PlantTypeID = @PlantTypeID" : "";
            string query = $@"SELECT v.Title, v.Description, v.VideoURL, v.ThumbnailURL, pt.TypeName
                              FROM Videos v
                              JOIN PlantTypes pt ON v.PlantTypeID = pt.PlantTypeID" + whereClause;

            DataTable dt = new DataTable();

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    if (plantTypeId.HasValue && plantTypeId.Value > 0)
                    {
                        cmd.Parameters.AddWithValue("@PlantTypeID", plantTypeId);
                    }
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
                rpVideos.DataSource = dt;
                rpVideos.DataBind();
                lblNoVideos.Visible = false;
            }
            else
            {
                rpVideos.DataSource = null;
                rpVideos.DataBind();
                lblNoVideos.Visible = true;
            }
        }

        protected void ddlPlantTypes_SelectedIndexChanged(object sender, EventArgs e)
        {
            int plantTypeId = Convert.ToInt32(ddlPlantTypes.SelectedValue);
            BindVideos(plantTypeId);
        }
    }
}