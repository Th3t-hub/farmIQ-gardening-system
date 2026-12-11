using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Web.Configuration;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace FarmIQ
{
    public partial class AddEditBook : System.Web.UI.Page
    {
        private string connectionString = WebConfigurationManager.ConnectionStrings["FarmIQDB"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindBookTypesDropdown();
                if (Request.QueryString["id"] != null)
                {
                    int bookId = Convert.ToInt32(Request.QueryString["id"]);
                    LoadBookData(bookId);
                    formTitle.InnerText = "စာအုပ်ပြင်ဆင်ရန်";
                }
                else
                {
                    formTitle.InnerText = "စာအုပ်အသစ်ထည့်ရန်";
                }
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

            ddlBookType.DataSource = dt;
            ddlBookType.DataTextField = "TypeName";
            ddlBookType.DataValueField = "BookTypeID";
            ddlBookType.DataBind();
        }

        private void LoadBookData(int bookId)
        {
            string query = "SELECT * FROM Books WHERE BookID = @BookID";
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@BookID", bookId);
                    con.Open();
                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.Read())
                    {
                        hdnBookId.Value = reader["BookID"].ToString();
                        txtTitle.Text = reader["Title"].ToString();
                        txtAuthor.Text = reader["Author"].ToString();
                        txtDescription.Text = reader["Description"].ToString();
                        ddlBookType.SelectedValue = reader["BookTypeID"].ToString();
                    }
                }
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            string query;
            string coverImagePath = "";
            string pdfPath = "";

            // Handle Cover Image Upload
            if (fuCoverImage.HasFile)
            {
                string fileName = Path.GetFileName(fuCoverImage.FileName);
                string filePath = Server.MapPath("~/images/books/") + fileName;
                fuCoverImage.SaveAs(filePath);
                coverImagePath = fileName;
            }

            // Handle PDF File Upload
            if (fuPDF.HasFile)
            {
                string fileName = Path.GetFileName(fuPDF.FileName);
                string filePath = Server.MapPath("~/pdf/books/") + fileName;
                fuPDF.SaveAs(filePath);
                pdfPath = fileName;
            }

            if (string.IsNullOrEmpty(hdnBookId.Value))
            {
                // INSERT new book
                query = "INSERT INTO Books (Title, Author, Description, BookTypeID, CoverImagePath, PDFPath) VALUES (@Title, @Author, @Description, @BookTypeID, @CoverImagePath, @PDFPath)";
            }
            else
            {
                // UPDATE existing book
                query = "UPDATE Books SET Title = @Title, Author = @Author, Description = @Description, BookTypeID = @BookTypeID" +
                        (string.IsNullOrEmpty(coverImagePath) ? "" : ", CoverImagePath = @CoverImagePath") +
                        (string.IsNullOrEmpty(pdfPath) ? "" : ", PDFPath = @PDFPath") +
                        " WHERE BookID = @BookID";
            }

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@Title", txtTitle.Text);
                    cmd.Parameters.AddWithValue("@Author", txtAuthor.Text);
                    cmd.Parameters.AddWithValue("@Description", txtDescription.Text);
                    cmd.Parameters.AddWithValue("@BookTypeID", ddlBookType.SelectedValue);

                    if (!string.IsNullOrEmpty(coverImagePath))
                    {
                        cmd.Parameters.AddWithValue("@CoverImagePath", coverImagePath);
                    }
                    else if (string.IsNullOrEmpty(hdnBookId.Value)) // New book without image
                    {
                        cmd.Parameters.AddWithValue("@CoverImagePath", DBNull.Value);
                    }

                    if (!string.IsNullOrEmpty(pdfPath))
                    {
                        cmd.Parameters.AddWithValue("@PDFPath", pdfPath);
                    }
                    else if (string.IsNullOrEmpty(hdnBookId.Value)) // New book without PDF
                    {
                        cmd.Parameters.AddWithValue("@PDFPath", DBNull.Value);
                    }

                    if (!string.IsNullOrEmpty(hdnBookId.Value))
                    {
                        cmd.Parameters.AddWithValue("@BookID", hdnBookId.Value);
                    }

                    con.Open();
                    cmd.ExecuteNonQuery();
                }
            }

            Response.Redirect("BookManagement.aspx");
        }
    }
}