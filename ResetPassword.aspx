<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="ResetPassword.aspx.cs" Inherits="FarmIQ.ResetPassword" %>

<!DOCTYPE html>
<html lang="en">
<head runat="server">
    <title>လျှို့ဝှက်နံပါတ် ပြန်လည်သတ်မှတ်ရန်</title>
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
                    <h2 class="text-center">လျှို့ဝှက်နံပါတ် ပြန်လည်သတ်မှတ်ရန်</h2>
                    <hr />
                    
                    <asp:Label ID="lblMessage" runat="server" CssClass="alert" Visible="false"></asp:Label>
                    
                    <asp:Panel ID="pnlResetForm" runat="server" Enabled="false">
                        <asp:HiddenField ID="hdnToken" runat="server" />
                        <asp:HiddenField ID="hdnUserId" runat="server" />

                        <div class="form-group">
                            <label>OTP Code</label>
                            <asp:TextBox ID="txtOTP" runat="server" CssClass="form-control" TextMode="SingleLine"></asp:TextBox>
                        </div>
                        <div class="form-group">
                            <label>လျှို့ဝှက်နံပါတ်အသစ်</label>
                            <asp:TextBox ID="txtNewPassword" runat="server" CssClass="form-control" TextMode="Password"></asp:TextBox>
                        </div>
                        <div class="form-group">
                            <label>လျှို့ဝှက်နံပါတ်အသစ် (အတည်ပြုရန်)</label>
                            <asp:TextBox ID="txtConfirmPassword" runat="server" CssClass="form-control" TextMode="Password"></asp:TextBox>
                        </div>

                        <asp:Button ID="btnReset" runat="server" Text="သိမ်းဆည်းရန်" OnClick="btnReset_Click" CssClass="btn btn-primary btn-block mt-3" />
                    </asp:Panel>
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