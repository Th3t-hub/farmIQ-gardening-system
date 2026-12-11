<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="UserChat.aspx.cs" Inherits="FarmIQ.UserChat" %>

<!DOCTYPE html>
<html lang="en">
<head runat="server">
    <title>Live Chatbox</title>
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
        <!-- Navbar -->
        <header>
            <nav class="navbar navbar-expand-lg navbar-light shadow">
                <div class="container d-flex justify-content-between align-items-center">
                    <a class="navbar-brand text-success logo h1 align-self-center" href="index.aspx">
                        FarmIQ
                    </a>
                </div>
            </nav>
        </header>

        <!-- Chat -->
        <main class="container mt-5">
            <div class="row">
                <div class="col-md-8 mx-auto">
                    <h2 class="text-center">Admin နှင့် Live Chat</h2>
                    <hr />

                    <asp:Panel ID="pnlNoChat" runat="server" Visible="false" CssClass="text-center">
                        <p class="lead">အကြံဉာဏ်များရယူရန် Live Chat မှတစ်ဆင့် မေးမြန်းနိုင်ပါသည်။</p>
                        <asp:Button ID="btnStartChat" runat="server" Text="Chat အသစ်စတင်ရန်" OnClick="btnStartChat_Click" CssClass="btn btn-primary mt-3" />
                    </asp:Panel>

                    <asp:Panel ID="pnlChatWindow" runat="server" Visible="false" CssClass="card">
                        <div class="card-header bg-primary text-white">
                            <asp:Label ID="lblChatStatus" runat="server">Admin နှင့် စကားပြောရန်</asp:Label>
                            <asp:LinkButton ID="btnEndChat" runat="server" CssClass="btn btn-danger btn-sm" Visible="false" OnClick="btnEndChat_Click">
                                <i class="fas fa-times-circle me-1"></i> Chat အဆုံးသတ်ရန်
                            </asp:LinkButton>
                        </div>
                        <div class="card-body chat-window" style="height: 400px; overflow-y: scroll;">
                            <div id="messagesList"></div>
                        </div>
                        <div class="card-footer">
                            <div class="input-group">
                                <asp:TextBox ID="txtMessage" runat="server" CssClass="form-control" placeholder="စာရိုက်ပါ..."></asp:TextBox>
                                <div class="input-group-append">
                                    <asp:Button ID="btnSend" runat="server" Text="ပို့ရန်" OnClick="btnSend_Click" CssClass="btn btn-primary" />
                                </div>
                            </div>
                        </div>
                    </asp:Panel>
                </div>
            </div>
        </main>

        <asp:HiddenField ID="hdnSessionId" runat="server" />
        <asp:HiddenField ID="hdnUserId" runat="server" />
        <asp:ScriptManager ID="ScriptManager1" runat="server" />
    </form>

    <!-- Scripts -->
    <script src="scripts/jquery-3.7.1.min.js"></script>
    <script src="scripts/jquery.signalR-2.4.3.min.js"></script>
    <script src="signalr/hubs"></script>
    <script src="scripts/chat.js"></script>

    <!-- Footer (outside form) -->
    
</body>
</html>
