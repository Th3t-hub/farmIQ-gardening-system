<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="PlantList.aspx.cs" Inherits="FarmIQ.PlantList" %>

<!DOCTYPE html>
<html lang="en">
<head runat="server">
    <title>အပင်များ စာရင်း</title>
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
            <h2 id="pageTitle" runat="server"></h2>
            <hr />

            <div class="row">
                <asp:Repeater ID="rpPlants" runat="server">
                    <ItemTemplate>
                        <div class="col-md-4 mb-4">
                            <div class="card h-100 product-card">
                                <a href='PlantDetails.aspx?id=<%# Eval("PlantID") %>'>
                                    <img class="card-img-top" src='<%# Eval("ImagePath", "images/plants/{0}") %>' alt='<%# Eval("Name") %>' style="height: 250px; object-fit: cover;" />
                                </a>
                                <div class="card-body text-center">
                                    <h4 class="h4 text-decoration-none text-dark"><%# Eval("Name") %></h4>
                                    <p class="card-text text-muted"><%# Eval("ScientificName") %></p>
                                    <a href='PlantDetails.aspx?id=<%# Eval("PlantID") %>' class="btn btn-success mt-3">အသေးစိတ်ကြည့်ရန်</a>
                                </div>
                            </div>
                        </div>
                    </ItemTemplate>
                </asp:Repeater>
                <asp:Label ID="lblNoPlants" runat="server" Text="ဤအမျိုးအစားအတွက် အပင်များမရှိသေးပါ" CssClass="alert alert-warning mx-auto mt-3" Visible="false"></asp:Label>
            </div>
        </main>

        <footer class="bg-success mt-5" id="tempaltemo_footer">
            <div class="w-100 py-3">
                <div class="container">
                    <div class="row pt-2">
                        <div class="col-12 text-center">
                            <p class="text-center text-black">Farm IQ</p>
                        </div>
                    </div>
                </div>
            </div>
        </footer>
    </form>
    <script src="assets/js/jquery-1.11.0.min.js"></script>
    <script src="assets/js/jquery-migrate-1.2.1.min.js"></script>
    <script src="assets/js/bootstrap.bundle.min.js"></script>
</body>
</html>