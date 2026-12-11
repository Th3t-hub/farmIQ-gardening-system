<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="PlantDetails.aspx.cs" Inherits="FarmIQ.PlantDetails" %>

<!DOCTYPE html>
<html lang="en">
<head runat="server">
    <title>အပင်အသေးစိတ်</title>
    <meta charset="utf-8">
    <meta name="viewport" content="width=device-width, initial-scale=1">
    <link rel="stylesheet" href="assets/css/bootstrap.min.css">
    <link rel="stylesheet" href="assets/css/templatemo.css">
    <link rel="stylesheet" href="assets/css/custom.css">
    <link rel="stylesheet" href="https://fonts.googleapis.com/css2?family=Roboto:wght@100;200;300;400;500;700;900&display=swap">
    <link rel="stylesheet" href="assets/css/fontawesome.min.css">
    <style>
        .plant-description {
            white-space: pre-line;   
            word-wrap: break-word;   
        }

    </style>
</head>
<body class="d-flex flex-column min-vh-100">
    <form id="form1" runat="server" class="flex-grow-1">
        <nav class="navbar navbar-expand-lg navbar-light shadow">
            <div class="container d-flex justify-content-between align-items-center">
                <a class="navbar-brand text-success logo h1 align-self-center" href="index.aspx">FarmIQ</a>
            </div>
        </nav>

        <main class="container mt-5">
            <h2 id="pageTitle" runat="server" class="text-center"></h2>
            <hr />

            <div class="row">
                <div class="col-md-8 mx-auto">
                    <asp:FormView ID="fvPlantDetails" runat="server">
                        <ItemTemplate>
                            <div class="row">
                                <div class="col-md-6 mb-4">
                                    <img class="img-fluid rounded" src='<%# Eval("ImagePath", "images/plants/{0}") %>' alt='<%# Eval("Name") %>' />
                                </div>
                                <div class="col-md-6 mb-4">
                                    <h4 class="h4"><%# Eval("Name") %></h4>
                                    <p class="text-muted">သိပ္ပံနာမည်: <%# Eval("ScientificName") %></p>
                                                    
                                    <p class="plant-description"><%# Eval("Description") %></p>

                                    <p><strong>အမျိုးအစား:</strong> <%# Eval("TypeName_MM") %></p>
                                    <% if (Session["UserID"] != null) { %>
                                        <a href="UserChat.aspx" class="btn btn-primary mt-3">အကြံဉာဏ်ရယူရန် Live Chat မှ မေးမြန်းပါ</a>
                                    <% } else { %>
                                        <a href="index.aspx?showlogin=true" class="btn btn-primary mt-3">အကြံဉာဏ်ရယူရန် Login ဝင်ပါ</a>
                                    <% } %>
                                </div>
                            </div>
                        </ItemTemplate>
                    </asp:FormView>
                    <a href="PlantList.aspx" class="btn btn-secondary mt-3">နောက်သို့ပြန်သွားရန်</a>
                </div>
            </div>
        </main>
</form>
        <footer class="bg-dark mt-auto" id="tempaltemo_footer">
            <div class="w-100 bg-black py-3">
                <div class="container">
                    <div class="row pt-2">
                        <div class="col-12 text-center">
                            <p class="text-center text-light">Welcome to FarmIQ</p>
                        </div>
                    </div>
                </div>
            </div>
        </footer>
    
    <script src="assets/js/jquery-1.11.0.min.js"></script>
    <script src="assets/js/jquery-migrate-1.2.1.min.js"></script>
    <script src="assets/js/bootstrap.bundle.min.js"></script>
</body>
</html>