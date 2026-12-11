<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="DiseaseIdentifier.aspx.cs" Inherits="FarmIQ.DiseaseIdentifier" %>

<!DOCTYPE html>
<html lang="en">
<head runat="server">
    <title>အပင်ရောဂါရှာဖွေခြင်း</title>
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
                <div class="col-md-10 mx-auto">
                    <h2 class="text-center">အပင်ရောဂါရှာဖွေခြင်း</h2>
                    <hr />

                    <asp:Panel ID="pnlLoggedIn" runat="server" Visible="false">
                        <div class="card p-4 search-container mb-4">
                            <div class="row mb-3 align-items-end">
                                <div class="col-md-5 form-group">
                                    <label for="ddlPlantTypes">အပင်အမျိုးအစားကို ရွေးပါ</label>
                                    <asp:DropDownList ID="ddlPlantTypes" runat="server" CssClass="form-control" AutoPostBack="true" OnSelectedIndexChanged="ddlPlantTypes_SelectedIndexChanged">
                                        <asp:ListItem Text="အားလုံး" Value="0"></asp:ListItem>
                                    </asp:DropDownList>
                                </div>
                                <div class="col-md-7 form-group">
                                    <label for="txtSearchQuery">ရှာဖွေထားသော ရောဂါများကိုအမှတ်စဉ်ဖြင့် ရှာဖွေပါ</label>
                                    <div class="input-group">
                                        <asp:TextBox ID="txtSearchQuery" runat="server" CssClass="form-control" placeholder="ဥပမာ: ရောဂါအမှတ်စဉ် ၁၅"></asp:TextBox>
                                        <div class="input-group-append">
                                            <asp:Button ID="btnSearch" runat="server" Text="ရှာဖွေရန်" OnClick="btnSearch_Click" CssClass="btn btn-primary" />
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </asp:Panel>

                    <asp:Panel ID="pnlLoggedOut" runat="server" Visible="false">
                        <div class="alert alert-info text-center">
                            <p class="lead">ရောဂါရှာဖွေမှုစနစ်ကို အသုံးပြုရန် အကောင့်ဝင်ရန်လိုအပ်ပါသည်။</p>
                            <a href="index.aspx?showlogin=true" class="btn btn-primary">အကောင့်ဝင်ရန်</a>
                        </div>
                    </asp:Panel>
                    
                    <asp:Repeater ID="rpDiseases" runat="server">
                        <ItemTemplate>
                            <div class="card mb-3">
                                <div class="card-body">
                                    <h5 class="card-title"><%# Eval("DiseaseName") %></h5>
                                    <h6 class="card-subtitle mb-2 text-muted">အပင်အမျိုးအစား: <%# Eval("TypeName_MM") %></h6>
                                    <hr />
                                    <h6><strong>လက္ခဏာများ:</strong></h6>
                                    <p class="card-text"><%# Eval("Symptoms") %></p>
                                    <h6><strong>ကုသနည်း:</strong></h6>
                                    <p class="card-text"><%# Eval("Treatment") %></p>
                                    <h6><strong>ကြိုတင်ကာကွယ်မှု:</strong></h6>
                                    <p class="card-text"><%# Eval("Prevention") %></p>
                                </div>
                            </div>
                        </ItemTemplate>
                    </asp:Repeater>
                    
                    <asp:Label ID="lblNoDiseases" runat="server" Text="ရောဂါများမရှိသေးပါ" CssClass="alert alert-warning mx-auto mt-3" Visible="false"></asp:Label>
                </div>
            </div>
        </main>
        
       
    </form>
    <script src="assets/js/jquery-1.11.0.min.js"></script>
    <script src="assets/js/bootstrap.bundle.min.js"></script>
</body>
</html>