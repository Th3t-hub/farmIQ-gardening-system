<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="CultivationAdvisor.aspx.cs" Inherits="FarmIQ.CultivationAdvisor" Async="true" %>
<!DOCTYPE html>
<html lang="en">
<head runat="server">
    <title>FarmIQ - စိုက်ပျိုးမှု အကြံပေးစနစ်</title>
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1">

    <!-- Bootstrap & Custom -->
    <link rel="stylesheet" href="assets/css/bootstrap.min.css" />
    <link rel="stylesheet" href="assets/css/templatemo.css" />
    <link rel="stylesheet" href="assets/css/custom.css" />
    <link rel="stylesheet" href="https://fonts.googleapis.com/css2?family=Roboto:wght@400;500;700&display=swap" />
    <link rel="stylesheet" href="assets/css/fontawesome.min.css" />

    <style>
        .gemini-btn {
            background: linear-gradient(90deg,#6a11cb,#2575fc);
            color: #fff;
            border-radius: 25px;
            padding: 10px 25px;
            font-weight: bold;
            transition: 0.3s;
        }
        .gemini-btn:hover {
            opacity: 0.9;
            transform: scale(1.05);
        }
        .loading-spinner {
            display: none;
            text-align: center;
            margin-top: 20px;
        }
        .advice-card {
            border-radius: 15px;
            box-shadow: 0 4px 12px rgba(0,0,0,0.1);
            transition: 0.3s;
        }
        .advice-card:hover {
            transform: translateY(-5px);
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <!-- Navbar -->
        <nav class="navbar navbar-expand-lg navbar-light shadow">
            <div class="container d-flex justify-content-between align-items-center">
                <a class="navbar-brand text-success logo h1 align-self-center" href="index.aspx">FarmIQ</a>
            </div>
        </nav>

        <main class="container mt-5">
            <div class="row">
                <div class="col-md-10 mx-auto">
                    <h2 class="text-center">🌱 AI စိုက်ပျိုးမှု အကြံပေးစနစ်</h2>
                    <hr />

                    <div class="card p-4">
                        <div class="row">
                            <div class="col-md-6 form-group">
                                <label>နေထိုင်ရာ</label>
                                <asp:DropDownList ID="ddlLocation" runat="server" CssClass="form-control">
                                    <asp:ListItem Text="--- ရွေးချယ်ပါ ---" Value="0"></asp:ListItem>
                                    <asp:ListItem Text="ကွန်ဒို" Value="Condo"></asp:ListItem>
                                    <asp:ListItem Text="ခြံဝန်း" Value="Farm"></asp:ListItem>
                                </asp:DropDownList>
                            </div>

                            <div class="col-md-6 form-group">
                                <label>တိုင်းဒေသကြီး / ပြည်နယ်</label>
                                <asp:DropDownList ID="ddlRegion" runat="server" CssClass="form-control" EnableEventValidation="false"></asp:DropDownList>
                            </div>
                        </div>

                        <!-- New extra info -->
                        <div class="row mt-3">
                            <div class="col-md-4">
                                <label>ရာသီဥတု</label>
                                <asp:DropDownList ID="ddlSeason" runat="server" CssClass="form-control">
                                    <asp:ListItem Text="--- ရွေးချယ်ပါ ---" Value="0" />
                                    <asp:ListItem Text="နွေရာသီ" Value="နွေရာသီ" />
                                    <asp:ListItem Text="မိုးရာသီ" Value="မိုးရာသီ" />
                                    <asp:ListItem Text="ဆောင်းရာသီ" Value="ဆောင်းရာသီ" />
                                </asp:DropDownList>
                            </div>
                            <div class="col-md-4">
                                <label>ခြံအကျယ် (m²)</label>
                                <asp:TextBox ID="txtFarmSize" runat="server" CssClass="form-control" placeholder="eg. 500"></asp:TextBox>
                            </div>
                            <div class="col-md-4">
                                <label>ရေထိန်းသိမ်းနိုင်မှု</label>
                                <asp:DropDownList ID="ddlWater" runat="server" CssClass="form-control">
                                    <asp:ListItem Text="--- ရွေးချယ်ပါ ---" Value="0" />
                                    <asp:ListItem Text="ကောင်းမွန်သော" Value="ကောင်းမွန်သော" />
                                    <asp:ListItem Text="သာမာန်" Value="သာမာန်" />
                                    <asp:ListItem Text="ရေမထိန်းနိုင်သော" Value="ရေမထိန်းနိုင်သော" />
                                </asp:DropDownList>
                            </div>
                        </div>

                        <div class="row mt-3">
                            <div class="col-md-12 text-center">
                                <asp:Button ID="btnGetAdvice" runat="server" Text="အကြံပြုချက်ရယူရန်" OnClick="btnGetAdvice_Click" CssClass="gemini-btn" />
                            </div>
                        </div>

                        <!-- Spinner -->
                        <div class="loading-spinner" id="loadingSpinner">
                            <div class="spinner-border text-primary" role="status">
                                <span class="sr-only">Loading...</span>
                            </div>
                            <p class="mt-2">AI အကြံပေးချက်ကို ရှာနေပါသည်...</p>
                        </div>
                    </div>
                </div>
            </div>

            <!-- Advice Result -->
            <div class="row mt-5" id="adviceResultPanel" runat="server" visible="false">
                <div class="col-md-10 mx-auto">
                    <h3 class="text-center">🤖 AI အကြံပြုချက်များ</h3>
                    <hr />
                    <div class="row" id="adviceCards" runat="server">
                        <!-- Cards will be injected from code-behind -->
                    </div>
                </div>
            </div>
        </main>

        <!-- Footer -->
       

        <!-- Scripts -->
        <script src="assets/js/jquery-1.11.0.min.js"></script>
        <script src="assets/js/bootstrap.bundle.min.js"></script>
        <script>
            function showSpinner() {
                document.getElementById("loadingSpinner").style.display = "block";
            }
            function hideSpinner() {
                document.getElementById("loadingSpinner").style.display = "none";
            }
        </script>
    </form>
</body>
</html>
