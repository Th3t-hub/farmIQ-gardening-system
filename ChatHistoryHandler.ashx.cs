using System;
using System.Web;
using System.Data;
using System.Data.SqlClient;
using System.Web.Configuration;
using System.Web.Script.Serialization;
using System.Collections.Generic;

namespace FarmIQ
{
    public class ChatHistoryHandler : IHttpHandler
    {
        private string connectionString = WebConfigurationManager.ConnectionStrings["FarmIQDB"].ConnectionString;

        public void ProcessRequest(HttpContext context)
        {
            context.Response.ContentType = "application/json";

            if (context.Request.QueryString["sessionId"] != null)
            {
                int sessionId = Convert.ToInt32(context.Request.QueryString["sessionId"]);

                string query = "SELECT SenderID, MessageText FROM ChatMessages WHERE SessionID = @SessionID ORDER BY Timestamp ASC";
                DataTable dt = new DataTable();

                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@SessionID", sessionId);
                        con.Open();
                        SqlDataAdapter da = new SqlDataAdapter(cmd);
                        da.Fill(dt);
                    }
                }

                var chatMessages = new List<object>();
                foreach (DataRow row in dt.Rows)
                {
                    chatMessages.Add(new { SenderId = row["SenderID"], MessageText = row["MessageText"] });
                }

                JavaScriptSerializer serializer = new JavaScriptSerializer();
                string json = serializer.Serialize(chatMessages);
                context.Response.Write(json);
            }
            else
            {
                context.Response.Write("[]");
            }
        }

        public bool IsReusable
        {
            get { return false; }
        }
    }
}