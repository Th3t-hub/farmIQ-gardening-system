using Microsoft.AspNet.SignalR;
using System.Data.SqlClient;
using System.Web.Configuration;
using System;
using System.Runtime.Remoting.Contexts;
using System.Text.RegularExpressions;

namespace FarmIQ
{
    public class ChatHub : Hub
    {
        private string connectionString = WebConfigurationManager.ConnectionStrings["FarmIQDB"].ConnectionString;

        public void SendMessage(int sessionId, int senderId, string message)
        {
            // Database မှာ message ကိုသိမ်းမယ်
            string query = "INSERT INTO ChatMessages (SessionID, SenderID, MessageText, Timestamp) VALUES (@SessionID, @SenderID, @MessageText, GETDATE())";

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@SessionID", sessionId);
                    cmd.Parameters.AddWithValue("@SenderID", senderId);
                    cmd.Parameters.AddWithValue("@MessageText", message);
                    con.Open();
                    cmd.ExecuteNonQuery();
                }
            }

            // Message ကို session ထဲမှာရှိတဲ့ user တွေဆီ broadcast လုပ်မယ်
            Clients.Group(sessionId.ToString()).receiveMessage(senderId, message);
        }

        public void JoinSession(int sessionId)
        {
            // Client ကို Chat session group ထဲကို ထည့်ပါ
            Groups.Add(Context.ConnectionId, sessionId.ToString());

            // "Admin has joined" ဆိုတဲ့ notification ကို session အတွင်းက user တွေကို ပို့ပါ
            string notification = "Admin has joined the conversation.";
            Clients.Group(sessionId.ToString()).receiveMessage(0, notification); // 0 ဆိုတာ system message အတွက်
        }

        public override System.Threading.Tasks.Task OnConnected()
        {
            // Admin က chat dashboard ကိုဝင်လာတဲ့အခါ Waiting list ကို update လုပ်ဖို့
            // Clients.All.updateWaitingList();
            return base.OnConnected();
        }

        // Admin တွေဆီကို Waiting list ကို update လုပ်ဖို့အတွက် notify လုပ်သည်
        public void UpdateWaitingList()
        {
            Clients.All.updateWaitingList();
        }

    }
}