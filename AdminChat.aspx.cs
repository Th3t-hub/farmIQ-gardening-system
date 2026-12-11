using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.Configuration;
using System.Web.UI.WebControls;
using System.Web.UI;
using Microsoft.AspNet.SignalR;
using System.Collections.Generic;
using System.Web.Script.Serialization;
using System.Web.Services;

namespace FarmIQ
{
    public partial class AdminChat : System.Web.UI.Page
    {
        private string connectionString = WebConfigurationManager.ConnectionStrings["FarmIQDB"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            // Admin role မှသာဝင်ခွင့်ပြုမည်
            if (Session["UserID"] == null || (int)Session["RoleID"] != 1)
            {
                Response.Redirect("index.aspx");
            }

            if (!IsPostBack)
            {
                BindWaitingChats();

                if (Request.QueryString["sessionId"] != null)
                {
                    int sessionId = Convert.ToInt32(Request.QueryString["sessionId"]);
                    hdnSessionId.Value = sessionId.ToString();
                    hdnUserId.Value = Session["UserID"].ToString();
                    hdnAdminName.Value = Session["Username"].ToString();

                    // Chat status ကိုစစ်ပြီး UI ကိုပြောင်းလဲပါ
                    string statusQuery = "SELECT Status, UserID FROM ChatSessions WHERE SessionID = @SessionID";
                    string status = "";
                    int userId = 0;
                    using (SqlConnection con = new SqlConnection(connectionString))
                    {
                        using (SqlCommand cmd = new SqlCommand(statusQuery, con))
                        {
                            cmd.Parameters.AddWithValue("@SessionID", sessionId);
                            con.Open();
                            SqlDataReader reader = cmd.ExecuteReader();
                            if (reader.Read())
                            {
                                status = reader["Status"].ToString();
                                userId = (int)reader["UserID"];
                            }
                        }
                    }

                    if (status == "Active")
                    {
                        btnEndChat.Visible = true;

                        // Active Chat User ရဲ့နာမည်ကို ပြသပါ
                        string usernameQuery = "SELECT FullName FROM Users WHERE UserID = @UserID";
                        using (SqlConnection con = new SqlConnection(connectionString))
                        {
                            using (SqlCommand cmd = new SqlCommand(usernameQuery, con))
                            {
                                cmd.Parameters.AddWithValue("@UserID", userId);
                                con.Open();
                                object result = cmd.ExecuteScalar();
                                if (result != null)
                                {
                                    lblActiveChatUser.Text = "Chatting with " + result.ToString();
                                    string script = $"loadChatHistory({sessionId}, {Session["UserID"]}, '{Session["Username"]}', '{result.ToString()}');";
                                    ScriptManager.RegisterStartupScript(this, GetType(), "LoadHistory", script, true);
                                }
                            }
                        }
                    }
                    else
                    {
                        string script = $"loadChatHistory({sessionId}, {Session["UserID"]}, '{Session["Username"]}', 'User');";
                        ScriptManager.RegisterStartupScript(this, GetType(), "LoadHistory", script, true);
                    }
                }
            }
        }

        // ... (ကျန်တဲ့ methods တွေက အရင်အတိုင်းပါ) ...

        [WebMethod]
        public static object GetWaitingChatsAjax()
        {
            string connectionString = WebConfigurationManager.ConnectionStrings["FarmIQDB"].ConnectionString;
            string query = @"SELECT s.SessionID, u.Username
                             FROM ChatSessions s
                             JOIN Users u ON s.UserID = u.UserID
                             WHERE s.Status = 'Waiting' ORDER BY s.CreatedAt DESC";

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

            var waitingChats = new List<object>();
            foreach (DataRow row in dt.Rows)
            {
                waitingChats.Add(new { SessionID = row["SessionID"], Username = row["Username"] });
            }

            return waitingChats;
        }

        [WebMethod]
        public static List<Message> GetChatHistory(int sessionId)
        {
            var messages = new List<Message>();
            string connStr = WebConfigurationManager.ConnectionStrings["FarmIQDB"].ConnectionString;
            string query = "SELECT SenderID, MessageText, Timestamp FROM ChatMessages WHERE SessionID = @SessionID ORDER BY Timestamp ASC";

            using (SqlConnection con = new SqlConnection(connStr))
            {
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@SessionID", sessionId);
                    con.Open();
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            messages.Add(new Message
                            {
                                SenderId = (int)reader["SenderID"],
                                MessageText = reader["MessageText"].ToString(),
                                Timestamp = (DateTime)reader["Timestamp"]
                            });
                        }
                    }
                }
            }
            return messages;
        }

        public class Message
        {
            public int SenderId { get; set; }
            public string MessageText { get; set; }
            public DateTime Timestamp { get; set; }
        }


        private void BindWaitingChats()
        {
            string query = @"SELECT s.SessionID, u.Username
                             FROM ChatSessions s
                             JOIN Users u ON s.UserID = u.UserID
                             WHERE s.Status = 'Waiting' ORDER BY s.CreatedAt DESC";

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    con.Open();
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    rpWaitingChats.DataSource = dt;
                    rpWaitingChats.DataBind();
                }
            }
        }

        protected void rpWaitingChats_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            if (e.CommandName == "JoinChat")
            {
                int sessionId = Convert.ToInt32(e.CommandArgument);
                int adminId = (int)Session["UserID"];

                string updateQuery = "UPDATE ChatSessions SET Status = 'Active', AdminID = @AdminID, LastActivity = GETDATE() WHERE SessionID = @SessionID";
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand(updateQuery, con))
                    {
                        cmd.Parameters.AddWithValue("@AdminID", adminId);
                        cmd.Parameters.AddWithValue("@SessionID", sessionId);
                        con.Open();
                        cmd.ExecuteNonQuery();
                    }
                }

                IHubContext hubContext = GlobalHost.ConnectionManager.GetHubContext<ChatHub>();
                hubContext.Clients.Group(sessionId.ToString()).receiveMessage(0, "Admin has joined the conversation.");

                Response.Redirect("AdminChat.aspx?sessionId=" + sessionId);
            }
        }

        protected void btnSend_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(hdnSessionId.Value))
            {
                return;
            }

            int sessionId = Convert.ToInt32(hdnSessionId.Value);
            int senderId = Convert.ToInt32(Session["UserID"]);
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
            if (string.IsNullOrEmpty(hdnSessionId.Value))
            {
                return;
            }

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
            hubContext.Clients.Group(sessionId.ToString()).receiveMessage(0, "Admin has left the chat. The conversation is now closed.");

            Response.Redirect("AdminChat.aspx");
        }
    }
}