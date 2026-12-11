<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Signup.aspx.cs" Inherits="FarmIQ.Signup" %>

<!DOCTYPE html>
<html lang="en">
<head runat="server">
    <title>FarmIQ - Signup</title>
    <meta charset="utf-8">
    <meta name="viewport" content="width=device-width, initial-scale=1">
    <link rel="stylesheet" href="assets/css/bootstrap.min.css">
    <link rel="stylesheet" href="assets/css/templatemo.css">
    <link rel="stylesheet" href="assets/css/custom.css">
    <link rel="stylesheet" href="https://fonts.googleapis.com/css2?family=Roboto:wght@100;200;300;400;500;700;900&display=swap">
    <link rel="stylesheet" href="assets/css/fontawesome.min.css">
</head>
<body>
    <form id="form1" runat="server">
        <nav class="navbar navbar-expand-lg navbar-light shadow">
            <div class="container d-flex justify-content-between align-items-center">
                <a class="navbar-brand text-success logo h1 align-self-center" href="index.aspx">FarmIQ</a>
            </div>
        </nav>

        <main class="container mt-5">
            <div class="row">
                <div class="col-md-6 mx-auto">
                    <h2 class="text-center">အကောင့်ဖွင့်ရန်</h2>
                    <hr />
                    
                    <asp:Label ID="lblMessage" runat="server" CssClass="alert alert-danger" Visible="false"></asp:Label>
                    
                    <div class="form-group">
                        <label>အမည်အပြည့်အစုံ</label>
                        <asp:TextBox ID="txtFullName" runat="server" CssClass="form-control"></asp:TextBox>
                    </div>
                    <div class="form-group">
                        <label>အသုံးပြုသူအမည်</label>
                        <asp:TextBox ID="txtUsername" runat="server" CssClass="form-control"></asp:TextBox>
                    </div>
                    <div class="form-group">
                        <label>အီးမေးလ်</label>
                        <asp:TextBox ID="txtEmail" runat="server" CssClass="form-control" TextMode="Email"></asp:TextBox>
                    </div>
                    <div class="form-group">
                        <label>ဖုန်းနံပါတ်</label>
                        <asp:TextBox ID="txtPhoneNumber" runat="server" CssClass="form-control"></asp:TextBox>
                    </div>
                    <div class="form-group">
                        <label>လျှို့ဝှက်နံပါတ်</label>
                        <asp:TextBox ID="txtPassword" runat="server" CssClass="form-control" TextMode="Password"></asp:TextBox>
                    </div>
                    
                    <asp:Button ID="btnSignup" runat="server" Text="အကောင့်ဖွင့်မည်" OnClick="btnSignup_Click" CssClass="btn btn-primary btn-block mt-3" />
                    
                  <div class="mt-3 text-center">
                    <a href="index.aspx?showlogin=true">အကောင့်ရှိပြီးသားလား? ဝင်ရောက်ရန်</a>
                </div>
                </div>
            </div>
        </main>

        <footer class="bg-dark mt-5" id="tempaltemo_footer">
            <div class="w-100 bg-black py-3">
                <div class="container">
                    <div class="row pt-2">
                        <div class="col-12 text-center">
                            <p class="text-center text-light">Copyright &copy; 2025 FarmIQ</p>
                        </div>
                    </div>
                </div>
            </div>
        </footer>
    </form>
</body>
</html>