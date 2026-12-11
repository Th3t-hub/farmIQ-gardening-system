using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.Configuration;
using System.Web.UI.WebControls;
using System.Collections.Generic;

namespace FarmIQ
{
    public partial class PlantList : System.Web.UI.Page
    {
        private string connectionString = WebConfigurationManager.ConnectionStrings["FarmIQDB"].ConnectionString;

        private Dictionary<string, string> myanmarTranslations = new Dictionary<string, string>
        {
            {"Fruit/Vegetable", "သီးပင်စားပင်"},
            {"Flower", "ပန်းပင်"},
            {"Medicinal Plant", "ဆေးဖက်ဝင်အပင်"}
        };

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (Request.QueryString["type"] != null)
                {
                    int plantTypeId = Convert.ToInt32(Request.QueryString["type"]);
                    BindPlants(plantTypeId, null);
                }
                else if (Request.QueryString["isindoor"] != null)
                {
                    bool isIndoor = Convert.ToBoolean(Request.QueryString["isindoor"]);
                    BindPlants(null, isIndoor);
                }
                else
                {
                    Response.Redirect("index.aspx");
                }
            }
        }

        private void BindPlants(int? plantTypeId, bool? isIndoor)
        {
            string title = "";
            string whereClause = "";

            if (plantTypeId.HasValue)
            {
                whereClause = " WHERE PlantTypeID = @PlantTypeID";
                string typeName = GetPlantTypeName(plantTypeId.Value);
                title = typeName + "များ စာရင်း";
            }
            else if (isIndoor.HasValue)
            {
                whereClause = " WHERE IsIndoor = @IsIndoor";
                title = isIndoor.Value ? "အိမ်တွင်းအပင်များ" : "အိမ်ပြင်အပင်များ";
            }

            pageTitle.InnerText = title;

            string query = $"SELECT PlantID, Name, ScientificName, ImagePath, IsIndoor FROM Plants {whereClause}";
            DataTable dt = new DataTable();

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    if (plantTypeId.HasValue)
                    {
                        cmd.Parameters.AddWithValue("@PlantTypeID", plantTypeId);
                    }
                    else if (isIndoor.HasValue)
                    {
                        cmd.Parameters.AddWithValue("@IsIndoor", isIndoor);
                    }
                    con.Open();
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    da.Fill(dt);
                }
            }

            if (dt.Rows.Count > 0)
            {
                rpPlants.DataSource = dt;
                rpPlants.DataBind();
                lblNoPlants.Visible = false;
            }
            else
            {
                rpPlants.DataSource = null;
                rpPlants.DataBind();
                lblNoPlants.Visible = true;
            }
        }

        private string GetPlantTypeName(int plantTypeId)
        {
            string typeName = "အပင်";
            string query = "SELECT TypeName FROM PlantTypes WHERE PlantTypeID = @PlantTypeID";

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@PlantTypeID", plantTypeId);
                    con.Open();
                    object result = cmd.ExecuteScalar();
                    if (result != null)
                    {
                        string englishName = result.ToString();
                        if (myanmarTranslations.ContainsKey(englishName))
                        {
                            typeName = myanmarTranslations[englishName];
                        }
                    }
                }
            }
            return typeName;
        }
    }
}