using System;
using System.Web.Security;
using System.Web.UI;

namespace FarmIQ
{
    public partial class Logout : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // Login ဝင်ထားမှသာ logout လုပ်ပါ
            if (Session["UserID"] != null)
            {
                Session.Clear();
                Session.Abandon();
                FormsAuthentication.SignOut();

                // SweetAlert2 နဲ့ notification ပြပြီးမှ redirect လုပ်ဖို့ JavaScript ကိုခေါ်ပါ
                string script = @"
                    <script>
                        Swal.fire({
                          title: 'အောင်မြင်ပါပြီ!',
                          text: 'အကောင့်မှ ထွက်ခွာခြင်းအောင်မြင်ပါသည်။',
                          icon: 'success',
                          showConfirmButton: false,
                          timer: 2000
                        }).then(function() {
                            window.location.href = 'index.aspx';
                        });
                    </script>";

                ClientScript.RegisterStartupScript(this.GetType(), "LogoutSuccess", script);
            }
            else
            {
                // Login မဝင်ထားရင် index ကို တိုက်ရိုက်ပို့ပါ
                Response.Redirect("index.aspx");
            }
        }
    }
}