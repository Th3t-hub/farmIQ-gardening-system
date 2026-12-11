using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web.Configuration;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.Script.Serialization;

namespace FarmIQ
{
    public partial class Dashboard : System.Web.UI.Page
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
                BindKeyStatistics();
                BindRecentActivity();
                string chartData = GetChartData();
                ScriptManager.RegisterStartupScript(this, GetType(), "DrawCharts", $"drawCharts({chartData});", true);
            }
        }

        private void BindKeyStatistics()
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();
                lblTotalPlants.Text = new SqlCommand("SELECT COUNT(*) FROM Plants", con).ExecuteScalar().ToString();
                lblTotalBooks.Text = new SqlCommand("SELECT COUNT(*) FROM Books", con).ExecuteScalar().ToString();
                lblTotalUsers.Text = new SqlCommand("SELECT COUNT(*) FROM Users", con).ExecuteScalar().ToString();
                lblTotalSubscribers.Text = new SqlCommand("SELECT COUNT(*) FROM Subscribers", con).ExecuteScalar().ToString();
            }
        }

        private string GetChartData()
        {
            var serializer = new JavaScriptSerializer();
            var chartData = new Dictionary<string, object>();

            // Pie Chart Data (Plants by Type)
            string pieQuery = @"SELECT pt.TypeName, COUNT(p.PlantID) AS PlantCount
                                FROM Plants p
                                JOIN PlantTypes pt ON p.PlantTypeID = pt.PlantTypeID
                                GROUP BY pt.TypeName";
            var pieData = new List<object>();
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand(pieQuery, con))
                {
                    con.Open();
                    SqlDataReader reader = cmd.ExecuteReader();
                    while (reader.Read())
                    {
                        pieData.Add(new { label = myanmarTranslations.ContainsKey(reader["TypeName"].ToString()) ? myanmarTranslations[reader["TypeName"].ToString()] : reader["TypeName"].ToString(), count = reader["PlantCount"] });
                    }
                }
            }
            chartData["pie"] = pieData;

            // Bar Chart Data (User Signups per Month)
            string barQuery = @"SELECT DATENAME(month, CreatedAt) AS Month, COUNT(UserID) AS UserCount
                                FROM Users
                                GROUP BY DATENAME(month, CreatedAt), MONTH(CreatedAt)
                                ORDER BY MONTH(CreatedAt)";
            var barData = new List<object>();
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand(barQuery, con))
                {
                    con.Open();
                    SqlDataReader reader = cmd.ExecuteReader();
                    while (reader.Read())
                    {
                        barData.Add(new { label = reader["Month"], count = reader["UserCount"] });
                    }
                }
            }
            chartData["bar"] = barData;

            return serializer.Serialize(chartData);
        }

        private void BindRecentActivity()
        {
            string query = @"
            SELECT TOP 10 * FROM 
            (
                SELECT 'New user ' + FullName + ' has signed up.' AS ActivityText, CreatedAt AS ActivityDate FROM Users
                UNION ALL
                SELECT 'New plant ' + Name + ' has been added.' AS ActivityText, DateAdded AS ActivityDate FROM Plants
            ) AS CombinedActivity
            ORDER BY ActivityDate DESC";

            DataTable dt = new DataTable();

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    con.Open();
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    da.Fill(dt);
                    rpRecentActivity.DataSource = dt;
                    rpRecentActivity.DataBind();
                }
            }
        }
    }
}