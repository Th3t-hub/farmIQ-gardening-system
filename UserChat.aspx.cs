using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.Configuration;
using System.Web.UI.WebControls;
using System.Web.UI;
using Microsoft.AspNet.SignalR;

namespace FarmIQ
{
    public partial class UserChat : System.Web.UI.Page
    {
        private string connectionString = WebConfigurationManager.ConnectionStrings["FarmIQDB"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["UserID"] == null)
            {
                Response.Redirect("Login.aspx");
            }

            if (!IsPostBack)
            {
                int currentUserId = (int)Session["UserID"];
                hdnUserId.Value = currentUserId.ToString();

                string query = "SELECT SessionID, Status, AdminID FROM ChatSessions WHERE UserID = @UserID AND Status != 'Closed'";

                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@UserID", currentUserId);
                        con.Open();
                        SqlDataReader reader = cmd.ExecuteReader();

                        if (reader.Read())
                        {
                            pnlChatWindow.Visible = true;
                            pnlNoChat.Visible = false;

                            int sessionId = (int)reader["SessionID"];
                            string status = reader["Status"].ToString();
                            hdnSessionId.Value = sessionId.ToString();

                            if (status == "Waiting")
                            {
                                lblChatStatus.Text = "Admin is not free, wait a minute.";
                                txtMessage.Enabled = false;
                                btnSend.Enabled = false;
                            }
                            else // Active
                            {
                                lblChatStatus.Text = "Chat with Admin";
                                txtMessage.Enabled = true;
                                btnSend.Enabled = true;
                                btnEndChat.Visible = true; // Chat active ဖြစ်နေရင် End Chat ကိုပြပါ
                            }

                            string script = $"loadChatHistory({sessionId}, {Session["UserID"]});";
                            ScriptManager.RegisterStartupScript(this, GetType(), "LoadHistory", script, true);
                        }
                        else
                        {
                            pnlNoChat.Visible = true;
                            pnlChatWindow.Visible = false;
                        }
                    }
                }
            }
        }

        protected void btnStartChat_Click(object sender, EventArgs e)
        {
            int currentUserId = (int)Session["UserID"];
            string query = "INSERT INTO ChatSessions (UserID, Status, CreatedAt, LastActivity) VALUES (@UserID, 'Waiting', GETDATE(), GETDATE()); SELECT SCOPE_IDENTITY();";

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@UserID", currentUserId);
                    con.Open();
                    int sessionId = Convert.ToInt32(cmd.ExecuteScalar());

                    // Admin တွေကို chat request အသစ်ဝင်လာကြောင်း notify လုပ်ပါ
                    IHubContext hubContext = GlobalHost.ConnectionManager.GetHubContext<ChatHub>();
                    hubContext.Clients.All.updateWaitingList();

                    Response.Redirect("UserChat.aspx?sessionId=" + sessionId);
                }
            }
        }

        protected void btnSend_Click(object sender, EventArgs e)
        {
            int sessionId = Convert.ToInt32(hdnSessionId.Value);
            int senderId = Convert.ToInt32(hdnUserId.Value);
            string message = txtMessage.Text;

            IHubContext hubContext = GlobalHost.ConnectionManager.GetHubContext<ChatHub>();
            hubContext.Clients.Group(sessionId.ToString()).receiveMessage(senderId, message);

            string query = "INSERT INTO ChatMessages (SessionID, SenderID, MessageText, Timestamp) VALUES (@SessionID, @SenderID, @MessageText, GETDATE())";
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@SessionID", sessionId);
                    cmd.Parameters.AddWithValue("@SenderId", senderId);
                    cmd.Parameters.AddWithValue("@MessageText", message);
                    con.Open();
                    cmd.ExecuteNonQuery();
                }
            }

            txtMessage.Text = "";
        }


        protected void btnEndChat_Click(object sender, EventArgs e)
        {
            int sessionId = Convert.ToInt32(hdnSessionId.Value);

            string updateQuery = "UPDATE ChatSessions SET Status = 'Closed', LastActivity = GETDATE() WHERE SessionID = @SessionID";
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand(updateQuery, con))
                {
                    cmd.Parameters.AddWithValue("@SessionID", sessionId);
                    con.Open();
                    cmd.ExecuteNonQuery();
                }
            }

            IHubContext hubContext = GlobalHost.ConnectionManager.GetHubContext<ChatHub>();
            hubContext.Clients.Group(sessionId.ToString()).receiveMessage(0, "User has left the chat. The conversation is now closed.");

            Response.Redirect("UserChat.aspx");
        }
    }
}