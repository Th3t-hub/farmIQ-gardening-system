using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.Configuration;
using System.Web.UI.WebControls;
using System.Collections.Generic;

namespace FarmIQ
{
    public partial class DiseaseIdentifier : System.Web.UI.Page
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
            bool isLoggedIn = Session["UserID"] != null;
            pnlLoggedIn.Visible = isLoggedIn;
            pnlLoggedOut.Visible = !isLoggedIn;

            if (isLoggedIn)
            {
                if (!IsPostBack)
                {
                    BindPlantTypesDropdown();
                    BindDiseases(0, "");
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

        private void BindDiseases(int plantTypeId, string searchQuery)
        {
            string whereClause = "";

            if (plantTypeId > 0)
            {
                whereClause = " WHERE d.PlantTypeID = @PlantTypeID";
            }

            if (!string.IsNullOrEmpty(searchQuery))
            {
                if (string.IsNullOrEmpty(whereClause))
                {
                    whereClause = " WHERE d.DiseaseName LIKE @SearchTerm OR d.Symptoms LIKE @SearchTerm";
                }
                else
                {
                    whereClause += " AND (d.DiseaseName LIKE @SearchTerm OR d.Symptoms LIKE @SearchTerm)";
                }
            }

            string query = $@"SELECT d.DiseaseName, d.Symptoms, d.Treatment, d.Prevention, pt.TypeName
                             FROM Diseases d
                             JOIN PlantTypes pt ON d.PlantTypeID = pt.PlantTypeID" + whereClause;

            DataTable dt = new DataTable();

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    if (plantTypeId > 0)
                    {
                        cmd.Parameters.AddWithValue("@PlantTypeID", plantTypeId);
                    }
                    if (!string.IsNullOrEmpty(searchQuery))
                    {
                        cmd.Parameters.AddWithValue("@SearchTerm", "%" + searchQuery + "%");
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
                rpDiseases.DataSource = dt;
                rpDiseases.DataBind();
                lblNoDiseases.Visible = false;
            }
            else
            {
                rpDiseases.DataSource = null;
                rpDiseases.DataBind();
                lblNoDiseases.Visible = true;
            }
        }

        protected void ddlPlantTypes_SelectedIndexChanged(object sender, EventArgs e)
        {
            int plantTypeId = Convert.ToInt32(ddlPlantTypes.SelectedValue);
            BindDiseases(plantTypeId, txtSearchQuery.Text);
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            int plantTypeId = Convert.ToInt32(ddlPlantTypes.SelectedValue);
            BindDiseases(plantTypeId, txtSearchQuery.Text);
        }
    }
}