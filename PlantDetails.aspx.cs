using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.Configuration;
using System.Web.UI.WebControls;
using System.Collections.Generic;
using System.Text.RegularExpressions;

namespace FarmIQ
{
    public partial class PlantDetails : System.Web.UI.Page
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
                if (Request.QueryString["id"] != null)
                {
                    int plantId = Convert.ToInt32(Request.QueryString["id"]);
                    BindPlantDetails(plantId);
                }
                else
                {
                    Response.Redirect("index.aspx");
                }
            }
        }

        private void BindPlantDetails(int plantId)
        {
            string query = @"SELECT p.PlantID, p.Name, p.ScientificName, p.Description, p.ImagePath, pt.TypeName 
                             FROM Plants p
                             JOIN PlantTypes pt ON p.PlantTypeID = pt.PlantTypeID
                             WHERE p.PlantID = @PlantID";
            DataTable dt = new DataTable();

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@PlantID", plantId);
                    con.Open();
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    da.Fill(dt);
                }
            }

            if (dt.Rows.Count > 0)
            {
                dt.Columns.Add("TypeName_MM", typeof(string));
                DataRow row = dt.Rows[0];
                string englishName = row["TypeName"].ToString();
                if (myanmarTranslations.ContainsKey(englishName))
                {
                    row["TypeName_MM"] = myanmarTranslations[englishName];
                }
                else
                {
                    row["TypeName_MM"] = englishName;
                }

                fvPlantDetails.DataSource = dt;
                fvPlantDetails.DataBind();
                pageTitle.InnerText = row["Name"].ToString() + " အသေးစိတ်";
            }
            else
            {
                Response.Redirect("index.aspx");
            }
        }

        // စာသားကို စာလုံးရေ 50 ပြည့်တိုင်း line break ထည့်ပေးမယ့် method
        public string WrapText(string text, int maxLength)
        {
            if (string.IsNullOrEmpty(text))
            {
                return string.Empty;
            }

            var words = text.Split(' ');
            var result = "";
            var currentLineLength = 0;

            foreach (var word in words)
            {
                if (currentLineLength + word.Length + 1 > maxLength)
                {
                    result += "<br />" + word;
                    currentLineLength = word.Length;
                }
                else
                {
                    if (result.Length > 0)
                    {
                        result += " ";
                        currentLineLength += 1;
                    }
                    result += word;
                    currentLineLength += word.Length;
                }
            }
            return result;
        }
    }
}