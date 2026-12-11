using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Web.Configuration;
using System.Web.Script.Serialization;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace FarmIQ
{
    public partial class CultivationAdvisor : System.Web.UI.Page
    {
        private string connectionString = WebConfigurationManager.ConnectionStrings["FarmIQDB"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["UserID"] == null)
            {
                Response.Redirect("index.aspx?showlogin=true");
            }

            if (!IsPostBack)
            {
                BindRegionsDropdown();
            }
        }

        private void BindRegionsDropdown()
        {
            string query = "SELECT RegionID, RegionName FROM Regions";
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

            ddlRegion.DataSource = dt;
            ddlRegion.DataTextField = "RegionName";
            ddlRegion.DataValueField = "RegionID";
            ddlRegion.DataBind();
            ddlRegion.Items.Insert(0, new ListItem("--- ရွေးချယ်ပါ ---", "0"));
        }

        protected async void btnGetAdvice_Click(object sender, EventArgs e)
        {
            // Show Spinner via JS
            ScriptManager.RegisterStartupScript(this, GetType(), "showSpinner", "showSpinner();", true);

            string location = ddlLocation.SelectedValue;
            string regionId = ddlRegion.SelectedValue;
            string season = ddlSeason.SelectedValue;
            string farmSize = txtFarmSize.Text.Trim();
            string water = ddlWater.SelectedValue;

            if (location == "0" || regionId == "0" || season == "0" || water == "0" || string.IsNullOrEmpty(farmSize))
            {
                adviceResultPanel.Visible = true;
                adviceCards.InnerHtml = "<div class='alert alert-warning'>အချက်အလက် အပြည့်စုံ ဖြည့်ပေးပါ။</div>";
                ScriptManager.RegisterStartupScript(this, GetType(), "hideSpinner", "hideSpinner();", true);
                return;
            }

            // Get Region info
            string climate = "", soilType = "";
            string query = "SELECT Climate, SoilType FROM Regions WHERE RegionID=@RegionID";
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@RegionID", regionId);
                    con.Open();
                    SqlDataReader rdr = cmd.ExecuteReader();
                    if (rdr.Read())
                    {
                        climate = rdr["Climate"].ToString();
                        soilType = rdr["SoilType"].ToString();
                    }
                }
            }

            // Prepare prompt for Gemini AI
            string prompt = $"I am in a {location} at {season} season, farm size {farmSize} m², water retention {water}, with {climate} climate and {soilType} soil. Suggest exactly 3 suitable crops with cultivation tips. Format response with crop name, short description, and image link if possible. Write in Burmese.";

            string aiAdvice = await GetAIRecommendationAsync(prompt);

            // ❌ မခွဲတော့ — တစ်ခုတည်းအဖြစ် ပြချင်တာ
            adviceCards.InnerHtml = $@"
        <div class='card p-4 shadow-sm'>
            <h5 class='mb-3'>🌱 Gemini AI အကြံပြုချက်</h5>
            <p style='white-space: pre-line;'>{aiAdvice}</p>
        </div>";

            adviceResultPanel.Visible = true;

            // Hide spinner
            ScriptManager.RegisterStartupScript(this, GetType(), "hideSpinner", "hideSpinner();", true);
        }


        private async Task<string> GetAIRecommendationAsync(string prompt)
        {
            // 1. Check cache first
            string cached = GetCachedResponse(prompt);
            if (!string.IsNullOrEmpty(cached))
            {
                return cached;
            }

            // 2. If no cache, call Gemini API
            string geminiApiKey = WebConfigurationManager.AppSettings["GeminiApiKey"];
            if (string.IsNullOrEmpty(geminiApiKey))
            {
                return "API Key ကို Web.config တွင်ထည့်သွင်းရန်လိုအပ်ပါသည်။";
            }

            string endpoint = "https://generativelanguage.googleapis.com/v1beta/models/gemini-2.5-flash:generateContent";
            var requestBody = new
            {
                contents = new[]
                {
                    new
                    {
                        parts = new[]
                        {
                            new { text = prompt }
                        }
                    }
                }
            };

            using (var httpClient = new HttpClient())
            {
                var json = new JavaScriptSerializer().Serialize(requestBody);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var uriBuilder = new UriBuilder(endpoint);
                var query = HttpUtility.ParseQueryString(uriBuilder.Query);
                query["key"] = geminiApiKey;
                uriBuilder.Query = query.ToString();
                string urlWithKey = uriBuilder.ToString();

                try
                {
                    var response = await httpClient.PostAsync(urlWithKey, content);
                    response.EnsureSuccessStatusCode();

                    var responseBody = await response.Content.ReadAsStringAsync();
                    var result = new JavaScriptSerializer().Deserialize<dynamic>(responseBody);
                    string aiResponse = result["candidates"][0]["content"]["parts"][0]["text"];

                    // Save to cache
                    SaveResponseToCache(prompt, aiResponse);

                    return aiResponse;
                }
                catch (HttpRequestException ex)
                {
                    return $"API ခေါ်ဆိုရာတွင် အမှားအယွင်းဖြစ်ပါသည်။ Error: {ex.Message}";
                }
                catch (Exception ex)
                {
                    return $"အကြံပေးချက်ရယူရာတွင် အမှားအယွင်းဖြစ်ပါသည်။ Error: {ex.Message}";
                }
            }
        }

        private string GetCachedResponse(string prompt)
        {
            string cachedResponse = null;
            string query = "SELECT ResponseText FROM AICache WHERE PromptText=@PromptText";

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@PromptText", prompt);
                    con.Open();
                    object result = cmd.ExecuteScalar();
                    if (result != null)
                    {
                        cachedResponse = result.ToString();
                    }
                }
            }
            return cachedResponse;
        }

        private void SaveResponseToCache(string prompt, string response)
        {
            string query = "INSERT INTO AICache (PromptText, ResponseText) VALUES (@PromptText, @ResponseText)";
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@PromptText", prompt);
                    cmd.Parameters.AddWithValue("@ResponseText", response);
                    con.Open();
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}
