using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Web;
using System.Web.Configuration;
using System.Web.Security;
using System.Web.UI.WebControls;
using System.Security.Cryptography;
using System.Text;
using System.Web.UI;

namespace FarmIQ
{
    public partial class index : System.Web.UI.Page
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
            if (!IsPostBack)
            {
                BindCarousel();
                BindPlantCategories();
                BindFeaturedPlants();
            }
        }

        private void BindPlantCategories()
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
            translatedDt.Columns.Add("TypeName_MM", typeof(string));

            foreach (DataRow row in dt.Rows)
            {
                string englishName = row["TypeName"].ToString();
                string myanmarName = myanmarTranslations.ContainsKey(englishName) ? myanmarTranslations[englishName] : englishName;
                translatedDt.Rows.Add(Convert.ToInt32(row["PlantTypeID"]), myanmarName);
            }

            rpPlantCategories.DataSource = translatedDt;
            rpPlantCategories.DataBind();
            rpFooterPlantLinks.DataSource = translatedDt;
            rpFooterPlantLinks.DataBind();
        }

        private void BindCarousel()
        {
            DataTable carouselData = new DataTable();
            // DataTable မှာ PlantID column ကိုထပ်ထည့်သည်
            carouselData.Columns.Add("PlantID", typeof(int));
            carouselData.Columns.Add("Name", typeof(string));
            carouselData.Columns.Add("TypeName_MM", typeof(string));
            carouselData.Columns.Add("Description", typeof(string));
            carouselData.Columns.Add("ImagePath", typeof(string));

            // SQL query မှာ p.PlantID ကိုထပ်ထည့်သည်
            string query = "SELECT TOP 1 p.PlantID, p.Name, p.Description, p.ImagePath, pt.TypeName FROM Plants p JOIN PlantTypes pt ON p.PlantTypeID = pt.PlantTypeID WHERE pt.TypeName = @TypeName ORDER BY NEWID()";

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();
                string[] categories = { "Fruit/Vegetable", "Flower", "Medicinal Plant" };
                foreach (var category in categories)
                {
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@TypeName", category);
                        SqlDataReader reader = cmd.ExecuteReader();
                        if (reader.Read())
                        {
                            string englishName = reader["TypeName"].ToString();
                            string myanmarName = myanmarTranslations.ContainsKey(englishName) ? myanmarTranslations[englishName] : englishName;

                            // DataTable ထဲကို PlantID ကိုထည့်သည်
                            carouselData.Rows.Add(reader["PlantID"], reader["Name"], myanmarName, reader["Description"], reader["ImagePath"]);
                        }
                        reader.Close();
                    }
                }
            }

            rpCarousel.DataSource = carouselData;
            rpCarousel.DataBind();
        }

        private void BindFeaturedPlants()
        {
            string query = @"SELECT TOP 9 PlantID, Name, ScientificName, ImagePath, Description 
                     FROM Plants 
                     WHERE IsFeatured = 1
                     ORDER BY NEWID()"; // ကျပန်းအစဉ်လိုက် 9 ပင်ကိုယူသည်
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

            rpFeaturedPlants.DataSource = dt;
            rpFeaturedPlants.DataBind();
        }

        private string HashPassword(string password)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
                StringBuilder builder = new StringBuilder();
                foreach (byte b in bytes)
                {
                    builder.Append(b.ToString("x2"));
                }
                return builder.ToString();
            }
        }

        protected void btnSubscribe_Click(object sender, EventArgs e)
        {
            string email = txtSubscribeEmail.Text.Trim();

            if (string.IsNullOrEmpty(email))
            {
                lblSubscribeMessage.Text = "Email ဖြည့်ပေးပါ။";
                lblSubscribeMessage.Visible = true;
                return;
            }

            // Email format မှန်မမှန်စစ်ဆေးရန်
            try
            {
                var mailAddress = new System.Net.Mail.MailAddress(email);
            }
            catch
            {
                lblSubscribeMessage.Text = "Email format မမှန်ကန်ပါ။";
                lblSubscribeMessage.Visible = true;
                return;
            }

            try
            {
                string query = "INSERT INTO Subscribers (Email, DateSubscribed) VALUES (@Email, GETDATE())";
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@Email", email);
                        con.Open();
                        cmd.ExecuteNonQuery();

                        lblSubscribeMessage.Text = "Subscribe လုပ်ခြင်းအောင်မြင်ပါပြီ။ ကျေးဇူးတင်ပါသည်။";
                        lblSubscribeMessage.ForeColor = System.Drawing.Color.LightGreen;
                        lblSubscribeMessage.Visible = true;
                        txtSubscribeEmail.Text = "";
                    }
                }
            }
            catch (SqlException ex)
            {
                if (ex.Number == 2627) // Unique constraint violation (Email is already subscribed)
                {
                    lblSubscribeMessage.Text = "ဤ email သည် subscribe လုပ်ထားပြီးသားဖြစ်ပါသည်။";
                    lblSubscribeMessage.ForeColor = System.Drawing.Color.Red;
                    lblSubscribeMessage.Visible = true;
                }
                else
                {
                    lblSubscribeMessage.Text = "Subscription လုပ်ရာတွင်အမှားအယွင်းဖြစ်ပါသည်။";
                    lblSubscribeMessage.ForeColor = System.Drawing.Color.Red;
                    lblSubscribeMessage.Visible = true;
                }
            }
        }
        public string TruncateDescription(string description, int maxLength)
        {
            if (string.IsNullOrEmpty(description) || description.Length <= maxLength)
            {
                return description;
            }
       
            return description.Substring(0, maxLength) + " <span style='color: green;'>......</span>";
        }

        protected void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtLoginUsername.Text.Trim();
            string password = txtLoginPassword.Text.Trim();
            string hashedPassword = HashPassword(password);

            string query = "SELECT UserID, Username, RoleID, IsActive FROM Users WHERE (Username = @Username OR Email = @Username) AND PasswordHash = @PasswordHash";

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@Username", username);
                    cmd.Parameters.AddWithValue("@PasswordHash", hashedPassword);

                    con.Open();
                    SqlDataReader reader = cmd.ExecuteReader();

                    if (reader.Read())
                    {
                        bool isActive = (bool)reader["IsActive"];
                        if (isActive)
                        {
                            int userId = (int)reader["UserID"];
                            int roleId = (int)reader["RoleID"];

                            Session["UserID"] = userId;
                            Session["RoleID"] = roleId;
                            Session["Username"] = reader["Username"].ToString();

                            string redirectUrl = "";
                            if (roleId == 1) // Admin
                            {
                                redirectUrl = "Dashboard.aspx";
                            }
                            else if (roleId == 2) // User
                            {
                                redirectUrl = "index.aspx";
                            }

                            string script = $@"
                        Swal.fire({{
                          title: 'ဝင်ရောက်ခြင်းအောင်မြင်ပါပြီ!',
                          text: 'FarmIQ website မှကြိုဆိုပါသည်။',
                          icon: 'success',
                          showConfirmButton: false,
                          timer: 1500
                        }}).then(function() {{
                            window.location.href = '{redirectUrl}';
                        }});
                    ";

                            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "LoginSuccess", script, true);
                        }
                        else
                        {
                            // Login မအောင်မြင်ရင် SweetAlert2 ကိုပြသပြီး modal ကိုပြန်ဖွင့်ပါ
                            string script = @"
                        Swal.fire({
                          title: 'အကောင့်ပိတ်ထားပါသည်',
                          text: 'သင့်အကောင့်ကို လုံခြုံရေးအရ သို့မဟုတ် အခြားအကြောင်းများကြောင့် ပိတ်ထားပါသည်။',
                          icon: 'warning',
                          confirmButtonText: 'OK'
                        }).then(function() {
                            $('#loginModal').modal('show');
                        });
                    ";
                            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "LoginFailed", script, true);
                        }
                    }
                    else
                    {
                        // Login မအောင်မြင်ရင် SweetAlert2 ကိုပြသပြီး modal ကိုပြန်ဖွင့်ပါ
                        string script = @"
                    Swal.fire({
                      title: 'ဝင်ရောက်၍မရပါ',
                      text: 'အသုံးပြုသူအမည် သို့မဟုတ် လျှို့ဝှက်နံပါတ်မှားယွင်းနေပါသည်။',
                      icon: 'error',
                      confirmButtonText: 'OK'
                    }).then(function() {
                        $('#loginModal').modal('show');
                    });
                ";
                        ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "LoginError", script, true);
                    }
                }
            }
        }
    }
}