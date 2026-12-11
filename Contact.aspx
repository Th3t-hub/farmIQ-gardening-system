<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Contact.aspx.cs" Inherits="FarmIQ.Contact" %>

<!DOCTYPE html>
<html lang="en">
<head runat="server">
    <title>ဆက်သွယ်ရန်</title>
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
                <div class="col-md-8 mx-auto">
                    <h2 class="text-center">ကျွန်ုပ်တို့ကိုဆက်သွယ်ရန်</h2>
                    <hr />
                    
                    <asp:Label ID="lblMessage" runat="server" CssClass="alert" Visible="false"></asp:Label>

                    <div class="card p-4">
                        <div class="form-group">
                            <label>အမည်</label>
                            <asp:TextBox ID="txtName" runat="server" CssClass="form-control" />
                        </div>
                        <div class="form-group">
                            <label>အီးမေးလ်</label>
                            <asp:TextBox ID="txtEmail" runat="server" CssClass="form-control" TextMode="Email" />
                        </div>
                        <div class="form-group">
                            <label>အကြောင်းအရာ</label>
                            <asp:TextBox ID="txtSubject" runat="server" CssClass="form-control" />
                        </div>
                        <div class="form-group">
                            <label>စာသား</label>
                            <asp:TextBox ID="txtMessage" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="5" />
                        </div>
                        <asp:Button ID="btnSend" runat="server" Text="ပို့ရန်" OnClick="btnSend_Click" CssClass="btn btn-success mt-3 w-100" />
                    </div>
                </div>
            </div>
        </main>

        <footer class="bg-success mt-5" id="tempaltemo_footer">
            <div class="w-100  py-3">
                <div class="container">
                    <div class="row pt-2">
                        <div class="col-12 text-center">
                            <p class="text-center text-light">2025 FarmIQ</p>
                        </div>
                    </div>
                </div>
            </div>
        </footer>
    </form>
</body>
</html>