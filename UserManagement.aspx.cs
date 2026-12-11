using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Web.Configuration;
using System.Web.UI.WebControls;

namespace FarmIQ
{
    public partial class UserManagement : System.Web.UI.Page
    {
        private string connectionString = WebConfigurationManager.ConnectionStrings["FarmIQDB"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindRolesDropdown();
                BindGridView();
            }
        }

        private void BindRolesDropdown()
        {
            string query = "SELECT RoleID, RoleName FROM Roles";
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

            ddlRoles.DataSource = dt;
            ddlRoles.DataTextField = "RoleName";
            ddlRoles.DataValueField = "RoleID";
            ddlRoles.DataBind();
            ddlRoles.Items.Insert(0, new ListItem("အားလုံး", "0"));
        }

        private void BindGridView()
        {
            string whereClause = "";

            if (ddlRoles.SelectedValue != "0")
            {
                whereClause += " WHERE u.RoleID = " + ddlRoles.SelectedValue;
            }

            if (!string.IsNullOrEmpty(txtSearch.Text))
            {
                if (whereClause == "")
                {
                    whereClause += " WHERE (u.FullName LIKE @SearchTerm OR u.Email LIKE @SearchTerm)";
                }
                else
                {
                    whereClause += " AND (u.FullName LIKE @SearchTerm OR u.Email LIKE @SearchTerm)";
                }
            }

            string query = @"SELECT u.UserID, u.FullName, u.Email, u.CreatedAt, u.LastLogin, u.IsActive, r.RoleName
                             FROM Users u
                             JOIN Roles r ON u.RoleID = r.RoleID" + whereClause;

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

                    gvUsers.DataSource = dt;
                    gvUsers.DataBind();
                }
            }
        }

        protected void ddlRoles_SelectedIndexChanged(object sender, EventArgs e)
        {
            BindGridView();
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            BindGridView();
        }

        protected void gvUsers_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            int userId = Convert.ToInt32(e.CommandArgument);

            if (e.CommandName == "ToggleStatus")
            {
                ToggleUserStatus(userId);
                BindGridView();
            }
            else if (e.CommandName == "DeleteUser")
            {
                DeleteUser(userId);
                BindGridView();
            }
        }

        private void ToggleUserStatus(int userId)
        {
            string query = "UPDATE Users SET IsActive = ~IsActive WHERE UserID = @UserID";
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@UserID", userId);
                    con.Open();
                    cmd.ExecuteNonQuery();
                }
            }
        }

        private void DeleteUser(int userId)
        {
            string query = "DELETE FROM Users WHERE UserID = @UserID";
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@UserID", userId);
                    con.Open();
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}