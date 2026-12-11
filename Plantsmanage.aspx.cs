using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Web.Configuration;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace FarmIQ
{
    public partial class Plantsmanage : System.Web.UI.Page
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
            string baseQuery = @"SELECT p.PlantID, p.Name, p.ScientificName, p.IsFeatured, p.IsIndoor, p.IsOutdoor, pt.TypeName, p.ImagePath
                                 FROM Plants p
                                 JOIN PlantTypes pt ON p.PlantTypeID = pt.PlantTypeID";

            if (ddlPlantTypes.SelectedValue != "0")
            {
                whereClause += $" WHERE p.PlantTypeID = {ddlPlantTypes.SelectedValue}";
            }

            if (ddlIndoorOutdoor.SelectedValue != "0")
            {
                bool isIndoorFilter = Convert.ToBoolean(ddlIndoorOutdoor.SelectedValue);
                if (string.IsNullOrEmpty(whereClause))
                {
                    whereClause += $" WHERE p.IsIndoor = @IsIndoorFilter OR p.IsOutdoor = @IsOutdoorFilter";
                }
                else
                {
                    whereClause += $" AND (p.IsIndoor = @IsIndoorFilter OR p.IsOutdoor = @IsOutdoorFilter)";
                }
            }

            if (!string.IsNullOrEmpty(txtSearch.Text))
            {
                if (string.IsNullOrEmpty(whereClause))
                {
                    whereClause += " WHERE p.Name LIKE @SearchTerm";
                }
                else
                {
                    whereClause += " AND p.Name LIKE @SearchTerm";
                }
            }

            string query = baseQuery + whereClause;

            DataTable dt = new DataTable();

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    if (ddlIndoorOutdoor.SelectedValue != "0")
                    {
                        bool isIndoorFilter = Convert.ToBoolean(ddlIndoorOutdoor.SelectedValue);
                        cmd.Parameters.AddWithValue("@IsIndoorFilter", isIndoorFilter);
                        cmd.Parameters.AddWithValue("@IsOutdoorFilter", !isIndoorFilter);
                    }
                    if (!string.IsNullOrEmpty(txtSearch.Text))
                    {
                        cmd.Parameters.AddWithValue("@SearchTerm", "%" + txtSearch.Text + "%");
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
                gvPlants.DataSource = dt;
                gvPlants.DataBind();
            }
            else
            {
                gvPlants.DataSource = null;
                gvPlants.DataBind();
            }
        }

        protected void ddlPlantTypes_SelectedIndexChanged(object sender, EventArgs e)
        {
            BindGridView();
        }

        protected void ddlIndoorOutdoor_SelectedIndexChanged(object sender, EventArgs e)
        {
            BindGridView();
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            BindGridView();
        }

        protected void gvPlants_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            int plantId = Convert.ToInt32(e.CommandArgument);

            if (e.CommandName == "ToggleFeatured")
            {
                ToggleFeaturedStatus(plantId);
                BindGridView();
            }
            else if (e.CommandName == "DeletePlant")
            {
                DeletePlant(plantId);
                BindGridView();
            }
        }

        protected void gvPlants_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            gvPlants.PageIndex = e.NewPageIndex;
            BindGridView();
        }

        private void ToggleFeaturedStatus(int plantId)
        {
            string query = "UPDATE Plants SET IsFeatured = ~IsFeatured WHERE PlantID = @PlantID";
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@PlantID", plantId);
                    con.Open();
                    cmd.ExecuteNonQuery();
                }
            }
        }

        private void DeletePlant(int plantId)
        {
            string query = "DELETE FROM Plants WHERE PlantID = @PlantID";
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@PlantID", plantId);
                    con.Open();
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}