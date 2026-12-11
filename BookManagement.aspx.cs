using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Web.Configuration;
using System.Web.UI.WebControls;

namespace FarmIQ
{
    public partial class BookManagement : System.Web.UI.Page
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
                BindBookTypesDropdown();
                BindGridView();
            }
        }

        private void BindBookTypesDropdown()
        {
            string query = "SELECT BookTypeID, TypeName FROM BookTypes";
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
            translatedDt.Columns.Add("BookTypeID", typeof(int));
            translatedDt.Columns.Add("TypeName", typeof(string));

            foreach (DataRow row in dt.Rows)
            {
                string englishName = row["TypeName"].ToString();
                string myanmarName = myanmarTranslations.ContainsKey(englishName) ? myanmarTranslations[englishName] : englishName;
                translatedDt.Rows.Add(Convert.ToInt32(row["BookTypeID"]), myanmarName);
            }

            ddlBookTypes.DataSource = translatedDt;
            ddlBookTypes.DataTextField = "TypeName";
            ddlBookTypes.DataValueField = "BookTypeID";
            ddlBookTypes.DataBind();
            ddlBookTypes.Items.Insert(0, new ListItem("အားလုံး", "0"));
        }

        private void BindGridView()
        {
            string whereClause = "";

            // Build the WHERE clause for filtering and searching
            if (ddlBookTypes.SelectedValue != "0")
            {
                whereClause += " WHERE b.BookTypeID = " + ddlBookTypes.SelectedValue;
            }

            if (!string.IsNullOrEmpty(txtSearch.Text))
            {
                if (whereClause == "")
                {
                    whereClause += " WHERE (b.Title LIKE @SearchTerm OR b.Author LIKE @SearchTerm)";
                }
                else
                {
                    whereClause += " AND (b.Title LIKE @SearchTerm OR b.Author LIKE @SearchTerm)";
                }
            }

            string query = @"SELECT b.BookID, b.Title, b.Author, b.CoverImagePath, b.PDFPath, bt.TypeName
                             FROM Books b
                             JOIN BookTypes bt ON b.BookTypeID = bt.BookTypeID" + whereClause;

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    if (!string.IsNullOrEmpty(txtSearch.Text))
                    {
                        cmd.Parameters.AddWithValue("@SearchTerm", "%" + txtSearch.Text + "%");
                    }

                    con.Open();
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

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
                    }
                    gvBooks.DataSource = dt;
                    gvBooks.DataBind();
                }
            }
        }

        protected void ddlBookTypes_SelectedIndexChanged(object sender, EventArgs e)
        {
            BindGridView();
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            BindGridView();
        }

        protected void gvBooks_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            int bookId = Convert.ToInt32(e.CommandArgument);
            if (e.CommandName == "DeleteBook")
            {
                DeleteBook(bookId);
                BindGridView();
            }
        }

        private void DeleteBook(int bookId)
        {
            string query = "DELETE FROM Books WHERE BookID = @BookID";
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@BookID", bookId);
                    con.Open();
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}