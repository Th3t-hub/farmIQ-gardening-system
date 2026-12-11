using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.Configuration;
using System.Web.UI.WebControls;
using System.Collections.Generic;

namespace FarmIQ
{
    public partial class ManualCultivationAdvisor : System.Web.UI.Page
    {
        private string connectionString = WebConfigurationManager.ConnectionStrings["FarmIQDB"].ConnectionString;

        private Dictionary<string, string> myanmarTranslations = new Dictionary<string, string>
        {
            {"Fruit/Vegetable", "သီးပင်စားပင်"},
            {"Flower", "ပန်းပင်"},
            {"Medicinal Plant", "ဆေးဖက်ဝင်အပင်"},
        };

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["UserID"] == null)
            {
                Response.Redirect("index.aspx?showlogin=true");
            }

            if (!IsPostBack)
            {
                BindPlantTypesDropdown();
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
            ddlPlantType.Items.Insert(0, new ListItem("--- ရွေးချယ်ပါ ---", "0"));
        }

        protected void btnGetAdvice_Click(object sender, EventArgs e)
        {
            string location = ddlLocation.SelectedValue;
            string plantTypeId = ddlPlantType.SelectedValue;
            string soilType = ddlSoilType.SelectedValue;
            string season = ddlSeason.SelectedValue;

            if (location == "0" || plantTypeId == "0" || soilType == "0" || season == "0")
            {
                adviceResultPanel.Visible = true;
                lblNoAdvice.Text = "အချက်အလက်အပြည့်အစုံရွေးချယ်ပေးပါ။";
                lblNoAdvice.Visible = true;
                return;
            }

            // Database ကနေ အကြံဉာဏ်တွေရှာပါ
            string queryTips = @"SELECT TipText, VideoURL FROM CultivationTips 
                             WHERE PlantTypeID = @PlantTypeID 
                             AND LocationType = @LocationType 
                             AND (SoilType = @SoilType OR SoilType = 'All')";

            DataTable tipsDt = new DataTable();

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand(queryTips, con))
                {
                    cmd.Parameters.AddWithValue("@PlantTypeID", plantTypeId);
                    cmd.Parameters.AddWithValue("@LocationType", location);
                    cmd.Parameters.AddWithValue("@SoilType", soilType);
                    con.Open();
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    da.Fill(tipsDt);
                }
            }

            // Database ကနေ သက်ဆိုင်ရာ ဗီဒီယိုတွေရှာပါ
            string queryVideos = @"SELECT TOP 3 Title, ThumbnailURL, VideoURL FROM Videos 
                                  WHERE PlantTypeID = @PlantTypeID ORDER BY NEWID()";
            DataTable videosDt = new DataTable();

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand(queryVideos, con))
                {
                    cmd.Parameters.AddWithValue("@PlantTypeID", plantTypeId);
                    con.Open();
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    da.Fill(videosDt);
                }
            }

            adviceResultPanel.Visible = true;
            if (tipsDt.Rows.Count > 0 || videosDt.Rows.Count > 0)
            {
                if (tipsDt.Rows.Count > 0)
                {
                    rpTips.DataSource = tipsDt;
                    rpTips.DataBind();
                }
                else
                {
                    rpTips.DataSource = null;
                    rpTips.DataBind();
                }

                if (videosDt.Rows.Count > 0)
                {
                    rpVideos.DataSource = videosDt;
                    rpVideos.DataBind();
                }
                else
                {
                    rpVideos.DataSource = null;
                    rpVideos.DataBind();
                }

                lblNoAdvice.Visible = false;
            }
            else
            {
                rpTips.DataSource = null;
                rpTips.DataBind();
                rpVideos.DataSource = null;
                rpVideos.DataBind();
                lblNoAdvice.Text = "သင်ရွေးချယ်ထားသော အချက်အလက်များအတွက် အကြံဉာဏ်မရှိပါ";
                lblNoAdvice.Visible = true;
            }
        }
    }
}