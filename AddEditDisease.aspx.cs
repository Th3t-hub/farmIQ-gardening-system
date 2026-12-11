using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.Configuration;
using System.Web.UI.WebControls;
using System.Collections.Generic;

namespace FarmIQ
{
    public partial class AddEditDisease : System.Web.UI.Page
    {
        private string connectionString = WebConfigurationManager.ConnectionStrings["FarmIQDB"].ConnectionString;
        private int diseaseId = 0;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["UserID"] == null || (int)Session["RoleID"] != 1)
            {
                Response.Redirect("index.aspx");
            }

            if (Request.QueryString["id"] != null)
            {
                diseaseId = Convert.ToInt32(Request.QueryString["id"]);
            }

            if (!IsPostBack)
            {
                BindPlantTypesDropdown();
                if (diseaseId > 0)
                {
                    LoadDiseaseData();
                    formTitle.InnerText = "ရောဂါပြင်ဆင်ရန်";
                }
                else
                {
                    formTitle.InnerText = "ရောဂါအသစ်ထည့်ရန်";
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

        private void LoadDiseaseData()
        {
            string query = "SELECT * FROM Diseases WHERE DiseaseID = @DiseaseID";
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@DiseaseID", diseaseId);
                    con.Open();
                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.Read())
                    {
                        hdnDiseaseId.Value = diseaseId.ToString();
                        txtDiseaseName.Text = reader["DiseaseName"].ToString();
                        ddlPlantType.SelectedValue = reader["PlantTypeID"].ToString();
                        txtSymptoms.Text = reader["Symptoms"].ToString();
                        txtTreatment.Text = reader["Treatment"].ToString();
                        txtPrevention.Text = reader["Prevention"].ToString();
                    }
                }
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            string diseaseName = txtDiseaseName.Text;
            int plantTypeId = Convert.ToInt32(ddlPlantType.SelectedValue);
            string symptoms = txtSymptoms.Text;
            string treatment = txtTreatment.Text;
            string prevention = txtPrevention.Text;

            string query;
            if (diseaseId > 0)
            {
                query = "UPDATE Diseases SET DiseaseName = @DiseaseName, PlantTypeID = @PlantTypeID, Symptoms = @Symptoms, Treatment = @Treatment, Prevention = @Prevention WHERE DiseaseID = @DiseaseID";
            }
            else
            {
                query = "INSERT INTO Diseases (DiseaseName, PlantTypeID, Symptoms, Treatment, Prevention) VALUES (@DiseaseName, @PlantTypeID, @Symptoms, @Treatment, @Prevention)";
            }

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@DiseaseName", diseaseName);
                    cmd.Parameters.AddWithValue("@PlantTypeID", plantTypeId);
                    cmd.Parameters.AddWithValue("@Symptoms", symptoms);
                    cmd.Parameters.AddWithValue("@Treatment", treatment);
                    cmd.Parameters.AddWithValue("@Prevention", prevention);

                    if (diseaseId > 0)
                    {
                        cmd.Parameters.AddWithValue("@DiseaseID", diseaseId);
                    }

                    con.Open();
                    cmd.ExecuteNonQuery();
                }
            }

            Response.Redirect("DiseaseManagement.aspx");
        }
    }
}