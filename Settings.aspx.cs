using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Web.Configuration;
using System.Web.UI.WebControls;

namespace FarmIQ
{
    public partial class Settings : System.Web.UI.Page
    {
        private string connectionString = WebConfigurationManager.ConnectionStrings["FarmIQDB"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadSettings();
            }
        }

        private void LoadSettings()
        {
            Dictionary<string, string> settings = new Dictionary<string, string>();
            string query = "SELECT SettingKey, SettingValue FROM Settings";

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    con.Open();
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            settings[reader["SettingKey"].ToString()] = reader["SettingValue"].ToString();
                        }
                    }
                }
            }

            // Form controls တွေထဲကို settings တွေထည့်သွင်းပါ
          
            if (settings.ContainsKey("MaintenanceMode")) chkMaintenanceMode.Checked = settings["MaintenanceMode"] == "True";
            if (settings.ContainsKey("AllowPublicSignup")) chkAllowPublicSignup.Checked = settings["AllowPublicSignup"] == "True";
            if (settings.ContainsKey("PasswordMinLength")) txtPasswordMinLength.Text = settings["PasswordMinLength"];
            if (settings.ContainsKey("MaxUploadSize")) txtMaxUploadSize.Text = settings["MaxUploadSize"];
            if (settings.ContainsKey("ItemsPerPage")) txtItemsPerPage.Text = settings["ItemsPerPage"];
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            Dictionary<string, string> settingsToSave = new Dictionary<string, string>
            {
                {"MaintenanceMode", chkMaintenanceMode.Checked.ToString()},
                {"AllowPublicSignup", chkAllowPublicSignup.Checked.ToString()},
                {"PasswordMinLength", txtPasswordMinLength.Text},
                {"MaxUploadSize", txtMaxUploadSize.Text},
                {"ItemsPerPage", txtItemsPerPage.Text}
            };

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();
                SqlTransaction transaction = con.BeginTransaction();
                try
                {
                    foreach (var setting in settingsToSave)
                    {
                        string query = "IF EXISTS (SELECT * FROM Settings WHERE SettingKey = @Key) " +
                                       "UPDATE Settings SET SettingValue = @Value WHERE SettingKey = @Key " +
                                       "ELSE " +
                                       "INSERT INTO Settings (SettingKey, SettingValue) VALUES (@Key, @Value)";

                        using (SqlCommand cmd = new SqlCommand(query, con, transaction))
                        {
                            cmd.Parameters.AddWithValue("@Key", setting.Key);
                            cmd.Parameters.AddWithValue("@Value", setting.Value);
                            cmd.ExecuteNonQuery();
                        }
                    }
                    transaction.Commit();
                    lblMessage.Text = "Settings သိမ်းဆည်းခြင်း အောင်မြင်ပါသည်။";
                    lblMessage.CssClass = "alert alert-success";
                    lblMessage.Visible = true;
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    lblMessage.Text = "Error: " + ex.Message;
                    lblMessage.CssClass = "alert alert-danger";
                    lblMessage.Visible = true;
                }
            }
        }
    }
}