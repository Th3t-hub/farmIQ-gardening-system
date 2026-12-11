<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="BookList.aspx.cs" Inherits="FarmIQ.BookList" %>

<!DOCTYPE html>
<html lang="en">
<head runat="server">
    <title>အပင်ဗဟုသုတ စာကြည့်တိုက်</title>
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
            <h2 class="text-center">အပင်ဗဟုသုတ စာကြည့်တိုက်</h2>
            <hr />

            <div class="row">
                <asp:Repeater ID="rpBooks" runat="server">
                    <ItemTemplate>
                        <div class="col-md-3 mb-4">
                            <div class="card h-100 book-card">
                                <a href='<%# Eval("PDFPath", "/pdf/books/{0}") %>' target="_blank">
                                    <img class="card-img-top" src='<%# Eval("CoverImagePath", "/images/books/{0}") %>' alt='<%# Eval("Title") %>' style="height: 250px; object-fit: cover;" />
                                </a>
                                <div class="card-body text-center">
                                    <h5 class="h5 text-decoration-none text-dark"><%# Eval("Title") %></h5>
                                    <p class="card-text text-muted">by <%# Eval("Author") %></p>
                                    <p class="card-text text-muted"><%# Eval("TypeName_MM") %></p>
                                    <% if (Session["UserID"] != null) { %>
                                        <a href='<%# Eval("PDFPath", "/pdf/books/{0}") %>' target="_blank" class="btn btn-primary mt-3">ဖတ်ရန်</a>
                                    <% } else { %>
                                        <a href="index.aspx?showlogin=true" class="btn btn-primary mt-3">ဖတ်ရန် Login ဝင်ပါ</a>
                                    <% } %>
                                </div>
                            </div>
                        </div>
                    </ItemTemplate>
                </asp:Repeater>
                <asp:Label ID="lblNoBooks" runat="server" Text="စာကြည့်တိုက်ထဲတွင် စာအုပ်များမရှိသေးပါ" CssClass="alert alert-warning mx-auto mt-3" Visible="false"></asp:Label>
            </div>
        </main>

        <footer class="bg-success mt-5" id="tempaltemo_footer">
            <div class="w-100  py-3">
                <div class="container">
                    <div class="row pt-2">
                        <div class="col-12 text-center">
                            <p class="text-center text-black">Library of FarmIQ</p>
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