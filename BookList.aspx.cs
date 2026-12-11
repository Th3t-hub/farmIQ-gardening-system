using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.Configuration;
using System.Web.UI.WebControls;
using System.Collections.Generic;

namespace FarmIQ
{
    public partial class BookList : System.Web.UI.Page
    {
        private string connectionString = WebConfigurationManager.ConnectionStrings["FarmIQDB"].ConnectionString;

        private Dictionary<string, string> myanmarTranslations = new Dictionary<string, string>
        {
            {"Fruit/Vegetable", "သီးပင်စားပင်"},
            {"Flower", "ပန်းပင်"},
            {"Medicinal Plant", "ဆေးဖက်ဝင်အပင်"},
            {"General Knowledge", "အထွေထွေဗဟုသုတ"}
        };

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindBooks();
            }
        }

        private void BindBooks()
        {
            string query = @"SELECT b.Title, b.Author, b.CoverImagePath, b.PDFPath, bt.TypeName
                             FROM Books b
                             JOIN BookTypes bt ON b.BookTypeID = bt.BookTypeID";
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
                rpBooks.DataSource = dt;
                rpBooks.DataBind();
                lblNoBooks.Visible = false;
            }
            else
            {
                rpBooks.DataSource = null;
                rpBooks.DataBind();
                lblNoBooks.Visible = true;
            }
        }
    }
}