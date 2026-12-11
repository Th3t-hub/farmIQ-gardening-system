using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Web.Configuration;
using System.Web.UI.WebControls;

namespace FarmIQ
{
    public partial class AddEditPlant : System.Web.UI.Page
    {
        private string connectionString = WebConfigurationManager.ConnectionStrings["FarmIQDB"].ConnectionString;
        private int plantId = 0;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["UserID"] == null || (int)Session["RoleID"] != 1)
            {
                Response.Redirect("index.aspx");
            }

            if (Request.QueryString["id"] != null)
            {
                plantId = Convert.ToInt32(Request.QueryString["id"]);
            }

            if (!IsPostBack)
            {
                BindPlantTypesDropdown();
                if (plantId > 0)
                {
                    LoadPlantData();
                    formTitle.InnerText = "အပင်ပြင်ဆင်ရန်";
                }
                else
                {
                    formTitle.InnerText = "အပင်အသစ်ထည့်ရန်";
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

        private void LoadPlantData()
        {
            string query = "SELECT * FROM Plants WHERE PlantID = @PlantID";
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@PlantID", plantId);
                    con.Open();
                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.Read())
                    {
                        hdnPlantId.Value = plantId.ToString();
                        txtName.Text = reader["Name"].ToString();
                        txtScientificName.Text = reader["ScientificName"].ToString();
                        txtDescription.Text = reader["Description"].ToString();
                        ddlPlantType.SelectedValue = reader["PlantTypeID"].ToString();

                        // DBNull value ကိုစစ်ဆေးပြီးမှ CheckBox ကို bind လုပ်ပါ
                        chkIsFeatured.Checked = reader["IsFeatured"] != DBNull.Value && (bool)reader["IsFeatured"];
                        chkIsIndoor.Checked = reader["IsIndoor"] != DBNull.Value && (bool)reader["IsIndoor"];
                        chkIsOutdoor.Checked = reader["IsOutdoor"] != DBNull.Value && (bool)reader["IsOutdoor"];
                    }
                }
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            string name = txtName.Text;
            string scientificName = txtScientificName.Text;
            string description = txtDescription.Text;
            int plantTypeId = Convert.ToInt32(ddlPlantType.SelectedValue);
            bool isFeatured = chkIsFeatured.Checked;
            bool isIndoor = chkIsIndoor.Checked;
            bool isOutdoor = chkIsOutdoor.Checked;
            string imagePath = "";

            if (fuPlantImage.HasFile)
            {
                string fileName = Path.GetFileName(fuPlantImage.PostedFile.FileName);
                string serverPath = Server.MapPath("~/images/plants/") + fileName;
                fuPlantImage.SaveAs(serverPath);
                imagePath = fileName;
            }

            string query;
            if (plantId > 0)
            {
                query = @"UPDATE Plants SET Name = @Name, ScientificName = @ScientificName, Description = @Description, 
                  PlantTypeID = @PlantTypeID, IsFeatured = @IsFeatured, IsIndoor = @IsIndoor, IsOutdoor = @IsOutdoor";
                if (!string.IsNullOrEmpty(imagePath))
                {
                    query += ", ImagePath = @ImagePath";
                }
                query += " WHERE PlantID = @PlantID";
            }
            else
            {
                query = @"INSERT INTO Plants (Name, ScientificName, Description, PlantTypeID, ImagePath, IsFeatured, IsIndoor, IsOutdoor) 
                  VALUES (@Name, @ScientificName, @Description, @PlantTypeID, @ImagePath, @IsFeatured, @IsIndoor, @IsOutdoor)";
            }

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@Name", name);
                    cmd.Parameters.AddWithValue("@ScientificName", scientificName);
                    cmd.Parameters.AddWithValue("@Description", description);
                    cmd.Parameters.AddWithValue("@PlantTypeID", plantTypeId);
                    cmd.Parameters.AddWithValue("@IsFeatured", isFeatured);
                    cmd.Parameters.AddWithValue("@IsIndoor", isIndoor);
                    cmd.Parameters.AddWithValue("@IsOutdoor", isOutdoor);

                    if (!string.IsNullOrEmpty(imagePath))
                    {
                        cmd.Parameters.AddWithValue("@ImagePath", imagePath);
                    }
                    else if (plantId == 0) // New Plant without image
                    {
                        cmd.Parameters.AddWithValue("@ImagePath", DBNull.Value);
                    }

                    if (plantId > 0)
                    {
                        cmd.Parameters.AddWithValue("@PlantID", plantId);
                    }

                    con.Open();
                    cmd.ExecuteNonQuery();
                }
            }

            Response.Redirect("Plantsmanage.aspx");
        }
    }
}